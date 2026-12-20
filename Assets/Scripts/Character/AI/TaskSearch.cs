using System;
using System.Collections.Generic;

// Either a queued task, or the two ends of a haul to storage
public class TaskSearchResult
{
    public Task Task;
    public Tile ItemTile;
    public Tile StorageTile;
}

// Runs on worker threads, so it must only read the request and snapshot
public static class TaskSearch
{
    private static readonly PriorityLevel[] _Levels = (PriorityLevel[])Enum.GetValues(typeof(PriorityLevel));

    public static TaskSearchResult FindTask(TaskRequest request, SearchSnapshot snapshot)
    {
        foreach (PriorityLevel level in _Levels)
        {
            for (int i = 0; i < request.Priorities.Length; i++)
            {
                if (request.Priorities[i] != level)
                {
                    continue;
                }

                TaskType type = (TaskType)i;
                TaskSearchResult result = type == TaskType.HAULING ? FindHaul(request, snapshot) : FindQueuedTask(request, snapshot, type);

                if (result != null)
                {
                    return result;
                }
            }
        }

        return null;
    }
    private static TaskSearchResult FindQueuedTask(TaskRequest request, SearchSnapshot snapshot, TaskType type)
    {
        if (snapshot.Tasks.TryGetValue(type, out Dictionary<Tile, Task> tasks) == false)
        {
            return null;
        }

        Tile tile = BFS_Search.GetClosestTile(snapshot.Regions, request.Start, tasks, (task) => request.IgnoredTasks.Contains(task) == false);

        if (tile == null)
        {
            return null;
        }

        TaskSearchResult result = new TaskSearchResult { Task = tasks[tile] };
        tasks.Remove(tile);

        return result;
    }
    private static TaskSearchResult FindHaul(TaskRequest request, SearchSnapshot snapshot)
    {
        if (snapshot.Storage.Count == 0)
        {
            return null;
        }

        // Items without space are skipped so they don't block hauling other types
        HashSet<ItemData> unstorable = new HashSet<ItemData>();

        while (true)
        {
            Tile itemTile = BFS_Search.GetClosestTile(snapshot.Regions, request.Start, snapshot.Items, (stack) => stack.IsStored == false && unstorable.Contains(stack.Item) == false);

            if (itemTile == null)
            {
                return null;
            }

            ItemStack itemStack = snapshot.Items[itemTile];
            Tile storageTile = BFS_Search.GetClosestTile(snapshot.Regions, itemTile, snapshot.Storage, (slot) => slot.CanStore(itemStack.Item));

            if (storageTile != null)
            {
                int amount = snapshot.ClaimStorage(storageTile, itemStack.Item, itemStack.Available);
                snapshot.ClaimItems(itemTile, amount);

                return new TaskSearchResult { ItemTile = itemTile, StorageTile = storageTile };
            }

            unstorable.Add(itemStack.Item);
        }
    }
}
