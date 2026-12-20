using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public static class InventoryManager
{
    public static List<Inventory> inventories = new List<Inventory>();
    static Action<Inventory> inventoryUpdateCallback;

    public static void CreateNewInventory(InventoryOwnerType type, Tile tile = null, CharacterController character = null)
    {
        Inventory inventory = new Inventory(); ;

        switch (type)
        {
            case InventoryOwnerType.TILE:

                tile.inventory = inventory;
                tile.ownerTile = tile;
                tile.inventory.owner = tile;
                break;

            case InventoryOwnerType.CHARACTER:

                character.inventory = inventory;
                character.ownerCharacter = character;
                character.inventory.owner = character;
                break;
        }
    }
    public static void DropInventory(Inventory inventory, Tile tile)
    {
        AddToTileInventory(inventory.item, tile, inventory.stackSize);

        inventory.ClearInventory();

        UpdateCallback(inventory);
    }
    public static void AddToTileInventory(ItemData type, Tile tile, int amount)
    {   
        int excess = tile.inventory.StoreItem(type, amount);

        if(excess != 0)
        {
            Tile temp = tile.GetNearestAvailableInventory(type, excess);

            if (temp != null)
            {
                AddToTileInventory(type, temp, excess);
                UpdateCallback(temp.inventory);
            }
        }

        UpdateCallback(tile.inventory);
        CharacterManager.ResetCharacterTaskIgnores();
    }
    public static void AddToTileInventory(Tile tile, Dictionary<ItemData, int> toDrop)
    {
        if(toDrop == null)
        {
            return;
        }

        foreach (ItemData type in toDrop.Keys)
        {
            AddToTileInventory(type, tile, toDrop[type]);
        }
    }
    public static void PickUp(CharacterController character, Tile tile, int amount = 0)
    {
        if(amount == 0)
        {
            PickUp(character, tile);
            return;
        }

        character.inventory.StoreItem(tile.inventory, amount);

        UpdateCallback(character.inventory);
        UpdateCallback(tile.inventory);
    }
    static void PickUp(CharacterController character, Tile tile)
    {
        if(character.inventory.item != tile.inventory.item)
        {
            SwitchInventories(character.inventory, tile.inventory);
            return;
        }
        else
        {
            character.inventory.StoreItem(tile.inventory);
            tile.inventory.queriedAmount -= tile.inventory.stackSize;

            UpdateCallback(character.inventory);
            UpdateCallback(tile.inventory);
        }
    }
    public static void SwitchInventories(Inventory inventory1, Inventory inventory2)
    {
        Inventory temp1 = inventory1.CloneInventory();
        Inventory temp2 = inventory2.CloneInventory();

        inventory1.ReplaceInventory(temp2);
        inventory2.ReplaceInventory(temp1);

        UpdateCallback(inventory1);
        UpdateCallback(inventory2);
    }
    public static void ClearInventory(Inventory inventory)
    {
        inventory.ClearInventory();

        UpdateCallback(inventory);
    }
    static void UpdateCallback(Inventory inventory)
    {
        if (inventoryUpdateCallback != null)
        {
            inventoryUpdateCallback(inventory);
        }

        if(inventory.owner.GetOwnerType() == InventoryOwnerType.CHARACTER)
        {
            return;
        }

        if(inventories.Contains(inventory) == false)
        {
            if(inventory.item != null)
            {
                inventories.Add(inventory);
            }
        }
        else
        {
            if(inventory.item == null || inventory.stackSize == 0)
            {
                inventories.Remove(inventory);
            }
        }
    }
    public static void SetInventoryUpdateCallback(Action<Inventory> callback)
    {
        inventoryUpdateCallback += callback;
    }
    public static void RemoveInventoryUpdateCallback(Action<Inventory> callback)
    {
        inventoryUpdateCallback -= callback;
    }
}