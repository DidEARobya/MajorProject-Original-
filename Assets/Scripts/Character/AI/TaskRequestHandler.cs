using System.Collections.Generic;

public class TaskRequest
{
    public readonly CharacterController Character;
    public readonly Tile Start;
    public readonly PriorityLevel[] Priorities;
    public readonly HashSet<Task> IgnoredTasks;

    public TaskRequest(CharacterController character)
    {
        Character = character;
        Start = character.currentTile;
        Priorities = character.priorityDict.levelList.ToArray();
        IgnoredTasks = new HashSet<Task>(character.ignoredTasks);
    }
}

public class TaskRequestHandler
{
    private static readonly ThreadedRequestQueue<TaskRequest, SearchSnapshot, TaskSearchResult> _Requests =
        new ThreadedRequestQueue<TaskRequest, SearchSnapshot, TaskSearchResult>(SearchSnapshot.Capture, TaskSearch.FindTask, ApplyResult);

    public static void RequestTask(CharacterController character)
    {
        if (character.requestedTask == true)
        {
            return;
        }

        character.TaskRequest = new TaskRequest(character);
        _Requests.Enqueue(character.TaskRequest);
    }
    public static void Update()
    {
        _Requests.Update();
    }
    private static void ApplyResult(TaskRequest request, TaskSearchResult result)
    {
        CharacterController character = request.Character;

        if (character.TaskRequest != request)
        {
            return;
        }

        character.TaskRequest = null;

        // The character may have started resting during the search
        if (result == null || character.CanTakeTasks == false)
        {
            return;
        }

        TaskManager taskManager = GameManager.GetTaskManager();

        // The world may have changed during the search, so both cases are checked again
        if (result.Task != null)
        {
            if (taskManager.TryClaimTask(result.Task) == true)
            {
                character.AssignTask(result.Task);
            }

            return;
        }

        Task haulTask = taskManager.CreateHaulToStorageTask(character, result.ItemTile, result.StorageTile);

        if (haulTask != null)
        {
            character.AssignTask(haulTask);
        }
    }
}
