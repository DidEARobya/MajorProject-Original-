using System.Collections.Generic;
using UnityEngine;

public class ItemStack
{
    public ItemData Item;
    public int Available;
    public bool IsStored;
}

public class StorageSlot
{
    public ItemData Item;
    public int Used;

    public bool CanStore(ItemData item)
    {
        return (Item == null || Item == item) && Used < item.maxStackSize;
    }
}

// Copy of everything the task and item searches need. Owned by one worker thread once captured
public class SearchSnapshot
{
    public RegionGraph Regions;
    public Dictionary<TaskType, Dictionary<Tile, Task>> Tasks;
    public Dictionary<Tile, ItemStack> Items = new Dictionary<Tile, ItemStack>();
    public Dictionary<Tile, StorageSlot> Storage = new Dictionary<Tile, StorageSlot>();

    // Main thread only
    public static SearchSnapshot Capture()
    {
        SearchSnapshot snapshot = new SearchSnapshot();

        snapshot.Regions = GameManager.GetRegionManager().GetGraph();
        snapshot.Tasks = GameManager.GetTaskManager().GetAvailableTasks();

        foreach (Inventory inventory in InventoryManager.inventories)
        {
            int available = inventory.GetAvailableAmount();

            if (available == 0)
            {
                continue;
            }

            snapshot.Items[inventory.owner.ownerTile] = new ItemStack { Item = inventory.item, Available = available, IsStored = inventory.isStored };
        }

        foreach (Tile tile in StorageManager.storageTiles)
        {
            snapshot.Storage[tile] = new StorageSlot { Item = tile.inventory.item, Used = tile.inventory.stackSize + tile.inventory.toBeStored };
        }

        return snapshot;
    }
    // Claims stop later requests in the same batch from picking the same target
    public void ClaimItems(Tile tile, int amount)
    {
        Items[tile].Available -= amount;

        if (Items[tile].Available <= 0)
        {
            Items.Remove(tile);
        }
    }
    public int ClaimStorage(Tile tile, ItemData item, int amount)
    {
        StorageSlot slot = Storage[tile];
        int claimed = Mathf.Min(amount, item.maxStackSize - slot.Used);

        slot.Item = item;
        slot.Used += claimed;

        return claimed;
    }
}
