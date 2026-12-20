using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class TaskManager
{
    Dictionary<TaskType, List<Task>> taskLists = new Dictionary<TaskType, List<Task>>();

    Action<Task> taskCreatedCallback;

    public void Init()
    {
        taskLists.Add(TaskType.CONSTRUCTION, new List<Task>());
        taskLists.Add(TaskType.MINING, new List<Task>());
        taskLists.Add(TaskType.AGRICULTURE, new List<Task>());
    }
    public void AddTask(Task task, TaskType type)
    {
        if(task == null)
        {
            return;
        }

        if (taskLists.ContainsKey(type) == false)
        {
            Debug.LogError("No task list for type: " + type);
            return;
        }

        if (taskLists[type].Contains(task) == true)
        {
            return;
        }

        taskLists[type].Add(task);

        if(taskCreatedCallback != null)
        {
            taskCreatedCallback(task);
        }
    }
    public void RemoveTask(Task task, TaskType type)
    {
        if (task == null || taskLists.ContainsKey(type) == false)
        {
            return;
        }

        if (taskLists[type].Contains(task) == true)
        {
            taskLists[type].Remove(task);
        }
    }
    public void AddTaskCallback(Action<Task> task)
    {
        taskCreatedCallback += task;
    }
    public void RemoveTaskCallback(Action<Task> task)
    {
        taskCreatedCallback -= task;
    }
    public Dictionary<TaskType, Dictionary<Tile, Task>> GetAvailableTasks()
    {
        Dictionary<TaskType, Dictionary<Tile, Task>> available = new Dictionary<TaskType, Dictionary<Tile, Task>>();

        foreach (KeyValuePair<TaskType, List<Task>> pair in taskLists)
        {
            Dictionary<Tile, Task> tasks = new Dictionary<Tile, Task>();

            foreach (Task task in pair.Value)
            {
                tasks[task.tile] = task;
            }

            available.Add(pair.Key, tasks);
        }

        return available;
    }
    public bool TryClaimTask(Task task)
    {
        return taskLists[task.taskType].Remove(task);
    }
    public int GetQueueSize(TaskType type)
    {
        return taskLists[type].Count;
    }

    public Task CreateHaulToStorageTask(CharacterController character, Tile itemTile, Tile storageTile)
    {
        Inventory inventory = itemTile.inventory;

        if (inventory.isStored == true || storageTile.inventory.isStored == false)
        {
            return null;
        }

        int amount = storageTile.inventory.CanBeStored(inventory.item, inventory.GetAvailableAmount());

        if (amount <= 0)
        {
            return null;
        }

        return new HaulTask(itemTile, (t) => { InventoryManager.DropInventory(character.inventory, storageTile); }, storageTile, (t) => { InventoryManager.PickUp(character, itemTile, amount); }, amount);
    }
    public HaulTask CreateHaulToJobSiteTask(RequirementTask jobSite, CharacterController character, ItemData type, Tile itemTile, int required)
    {
        if (itemTile.inventory.item != type)
        {
            return null;
        }

        int amount = Mathf.Min(required, itemTile.inventory.GetAvailableAmount());

        if (amount <= 0)
        {
            return null;
        }

        return new HaulTask(itemTile, (t) => { jobSite.StoreComponent(character.inventory); }, jobSite.tile, (t) => { InventoryManager.PickUp(character, itemTile, amount); }, amount, jobSite);
    }
}
