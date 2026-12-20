using UnityEngine;

public class PathRequest
{
    public readonly CharacterController Character;
    public readonly Tile Start;
    public readonly Tile Destination;
    public readonly bool AcceptNeighbours;

    public PathRequest(CharacterController character, Tile destination, bool acceptNeighbours)
    {
        Character = character;
        Start = character.nextTile;
        Destination = destination;
        AcceptNeighbours = acceptNeighbours;
    }
}

public class PathSnapshot
{
    public Path_TileGraph Tiles;
    public RegionGraph Regions;
}

public class PathRequestHandler
{
    private static readonly ThreadedRequestQueue<PathRequest, PathSnapshot, Path_AStar> _Requests =
        new ThreadedRequestQueue<PathRequest, PathSnapshot, Path_AStar>(CaptureSnapshot, FindPath, ApplyResult);

    public static void RequestPath(CharacterController character, Tile destination, bool acceptNeighbours)
    {
        PathRequest request = new PathRequest(character, destination, acceptNeighbours);

        character.StartPathRequest(request);
        _Requests.Enqueue(request);
    }
    public static void Update()
    {
        _Requests.Update();
    }
    private static PathSnapshot CaptureSnapshot()
    {
        return new PathSnapshot { Tiles = GameManager.GetWorldGrid().GetPathGraph(), Regions = GameManager.GetRegionManager().GetGraph() };
    }
    private static Path_AStar FindPath(PathRequest request, PathSnapshot snapshot)
    {
        Path_AStar path = new Path_AStar();

        if (path.IsRegionPathable(snapshot.Regions, request.Start, request.Destination) == false)
        {
            return null;
        }

        if (path.TilePathfind(snapshot.Tiles, request.Start, request.Destination, request.AcceptNeighbours) == false)
        {
            return null;
        }

        return path;
    }
    private static void ApplyResult(PathRequest request, Path_AStar path)
    {
        CharacterController character = request.Character;

        // Replaced or cancelled during the search
        if (character.PathRequest != request)
        {
            return;
        }

        if (path == null)
        {
            Debug.Log("No Path");
            character.CancelPath();
            character.FailActiveTask();
            return;
        }

        character.CompletePathRequest(path);
    }
}
