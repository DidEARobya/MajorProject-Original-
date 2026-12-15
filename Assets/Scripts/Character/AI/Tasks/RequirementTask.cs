using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.Tilemaps;

public class RequirementTask : Task
{
    public Dictionary<ItemData, int> requirements;
    public Dictionary<ItemData, int> storedRequirements;

    bool isInitialised = false;

    private ItemRequest _ItemRequest;

    public override bool IsWaiting => _ItemRequest != null;

    public RequirementTask(Tile _tile, Action<Task> _taskCompleteCallback, TaskType type, Dictionary<ItemData, int> _requirements, bool _isFloor, float _taskTime = 1) : base(_tile, _taskCompleteCallback, type, _isFloor, _taskTime)
    {
        requirements = _requirements;

        storedRequirements = new Dictionary<ItemData, int>();

        if(isFloor == true)
        {
            AddTaskCompleteCallback((t) => { if (tile.taskDisplayObject != null) { GameObject.Destroy(tile.taskDisplayObject); }; });

            if (tile.taskDisplayObject == null)
            {
                tile.taskDisplayObject = new GameObject();
                tile.taskDisplayObject.transform.SetParent(tile.tileObj.transform, true);
                tile.taskDisplayObject.name = "TASK";
                tile.taskDisplayObject.transform.position = tile.tileObj.transform.position;

                SpriteRenderer taskRenderer = tile.taskDisplayObject.AddComponent<SpriteRenderer>();
                taskRenderer.sprite = GameManager.GetTileSpriteController().GetFloorSprite(FloorType.TASK_FLOOR);
                taskRenderer.sortingLayerName = "Foreground";
            }
        }
    }
    public override void InitTask(CharacterController character)
    {
        if (character.inventory.item != null)
        {
            InventoryManager.DropInventory(character.inventory, character.currentTile);
        }

        base.InitTask(character);

        if (isInitialised == true)
        {
            return;
        }

        // Set first, as a failed search cancels the task and resets this
        isInitialised = true;
        CreateHaulTask();
    }
    public override void DoWork(float workTime)
    {
        if (CheckIfRequirementsFulfilled() == false)
        {
            CreateHaulTask();
            return;
        }

        base.DoWork(workTime);
    }
    public void StoreComponent(Inventory inventory)
    {
        if(inventory.item == null)
        {
            return;
        }

        int amount = inventory.stackSize;

        if(requirements.ContainsKey(inventory.item) == false)
        {
            InventoryManager.DropInventory(worker.inventory, worker.currentTile);
            return;
        }

        if (storedRequirements.ContainsKey(inventory.item) == false)
        {
            storedRequirements.Add(inventory.item, amount);
            InventoryManager.ClearInventory(inventory);
            return;
        }

        if (storedRequirements[inventory.item] + amount > requirements[inventory.item])
        {
            int excess = (storedRequirements[inventory.item] + amount);

            inventory.stackSize -= amount;
            storedRequirements[inventory.item] = requirements[inventory.item];

            InventoryManager.AddToTileInventory(inventory.item, worker.currentTile, excess);
        }
        else
        {
            storedRequirements[inventory.item] += amount;
            InventoryManager.ClearInventory(inventory);
        }
    }
    void CreateHaulTask()
    {
        foreach (ItemData item in requirements.Keys)
        {
            if (storedRequirements.ContainsKey(item) == false)
            {
                storedRequirements.Add(item, 0);
            }

            if (storedRequirements[item] != requirements[item])
            {
                int remaining = Mathf.Abs(storedRequirements[item] - requirements[item]);

                _ItemRequest = ItemRequestHandler.RequestItem(this, worker.currentTile, item, remaining);
                return;
            }
        }

        PathRequestHandler.RequestPath(worker, tile, true);
    }
    public void OnItemSearchComplete(ItemRequest request, Tile itemTile)
    {
        // Replaced or cancelled during the search
        if (_ItemRequest != request)
        {
            return;
        }

        _ItemRequest = null;

        if (itemTile == null)
        {
            CancelTask(true, true);
            return;
        }

        HaulTask haulTask = GameManager.GetTaskManager().CreateHaulToJobSiteTask(this, worker, request.Item, itemTile, request.Amount);

        if (haulTask == null)
        {
            // The items were taken during the search, so look again
            CreateHaulTask();
            return;
        }

        worker.SetActiveTask(haulTask, true);
    }
    bool CheckIfRequirementsFulfilled()
    {
        return storedRequirements.Keys.Count == requirements.Keys.Count && storedRequirements.Keys.All(k => requirements.ContainsKey(k) && object.Equals(requirements[k], storedRequirements[k]));
    }
    public override void CancelTask(bool isCancelled, bool toIgnore = false)
    {
        isInitialised = false;
        _ItemRequest = null;
        tile.accessibility = Accessibility.ACCESSIBLE;

        if(isCancelled == false)
        {
            if (storedRequirements.Count > 0)
            {
                InventoryManager.AddToTileInventory(tile, storedRequirements);
                storedRequirements.Clear();
            }

            if (isFloor == true)
            {
                if (tile.taskDisplayObject != null)
                {
                    GameObject.Destroy(tile.taskDisplayObject);
                }
            }
            else if (tile.installedObject != null)
            {
                tile.UninstallObject();
            }
        }

        base.CancelTask(isCancelled, toIgnore);
    }
}
