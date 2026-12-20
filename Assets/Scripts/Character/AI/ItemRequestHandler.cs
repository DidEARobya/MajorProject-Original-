public class ItemRequest
{
    public readonly RequirementTask Task;
    public readonly Tile Start;
    public readonly ItemData Item;
    public readonly int Amount;

    public ItemRequest(RequirementTask task, Tile start, ItemData item, int amount)
    {
        Task = task;
        Start = start;
        Item = item;
        Amount = amount;
    }
}

// Finds materials for job sites
public class ItemRequestHandler
{
    private static readonly ThreadedRequestQueue<ItemRequest, SearchSnapshot, Tile> _Requests =
        new ThreadedRequestQueue<ItemRequest, SearchSnapshot, Tile>(SearchSnapshot.Capture, FindItem, ApplyResult);

    public static ItemRequest RequestItem(RequirementTask task, Tile start, ItemData item, int amount)
    {
        ItemRequest request = new ItemRequest(task, start, item, amount);
        _Requests.Enqueue(request);

        return request;
    }
    public static void Update()
    {
        _Requests.Update();
    }
    private static Tile FindItem(ItemRequest request, SearchSnapshot snapshot)
    {
        Tile tile = BFS_Search.GetClosestTile(snapshot.Regions, request.Start, snapshot.Items, (stack) => stack.Item == request.Item);

        if (tile != null)
        {
            snapshot.ClaimItems(tile, request.Amount);
        }

        return tile;
    }
    private static void ApplyResult(ItemRequest request, Tile itemTile)
    {
        request.Task.OnItemSearchComplete(request, itemTile);
    }
}
