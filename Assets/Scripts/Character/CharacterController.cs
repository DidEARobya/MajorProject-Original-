using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Experimental.AI;

public class CharacterController : InventoryOwner
{
    public new float x
    {
        get { return Mathf.Lerp(currentTile.x, nextTile.x, movementPercentage);}
    }
    public new float y
    {
        get { return Mathf.Lerp(currentTile.y, nextTile.y, movementPercentage); }
    }

    public GameObject characterObj;
    public Inventory inventory;
     
    public Tile currentTile;
    public Tile nextTile;
    public Tile destinationTile;

    public Path_AStar pathFinder;

    float movementPercentage = 0f;
    float movementSpeed = 2f;

    public float workSpeed = 20f;

    public Task activeTask;
    public List<Task> taskList = new List<Task>();

    public HashSet<Task> ignoredTasks = new HashSet<Task>(); 

    private const float _IgnoredTaskRetryTime = 5f;
    private float _IgnoredTaskTimer = 0f;

    Action<CharacterController> characterUpdateCallback;
    
    public List<TaskType> priorityList = new List<TaskType>();
    public TaskPriorityDict priorityDict;
    public GameObject priorityDisplay;

    GOAP_Agent goapAgent;

    public TaskRequest TaskRequest;
    public PathRequest PathRequest { get; private set; }

    private PathRequest _LastPathRequest;

    public bool CanTakeTasks => goapAgent.CanTakeTasks;

    public bool requestedTask => TaskRequest != null;
    public bool requestedPath => PathRequest != null;

    public CharacterController(Tile tile) : base (InventoryOwnerType.CHARACTER)
    {
        currentTile = tile;
        nextTile = currentTile;
        destinationTile = currentTile;

        goapAgent = new GOAP_Agent(this);
        InventoryManager.CreateNewInventory(ownerType, null, this);

        priorityList.Add(TaskType.CONSTRUCTION);
        priorityList.Add(TaskType.MINING);
        priorityList.Add(TaskType.AGRICULTURE);
        priorityList.Add(TaskType.HAULING);

        priorityDict = new TaskPriorityDict();
        priorityDict.Init(this);
    }
    public void SetCharacterObj(GameObject obj)
    {
        characterObj = obj;
    }
    public void Update(float deltaTime)
    {
        UpdateIgnoredTasks(deltaTime);
        goapAgent.Update(deltaTime);

        if (requestedPath == true)
        {
            return;
        }

        if (pathFinder != null || currentTile != nextTile)
        {
            goapAgent.stamina -= 0.25f * deltaTime;
            TraversePath(deltaTime);
        }
    }
    // Retries failed tasks, even if nothing in the world has changed
    private void UpdateIgnoredTasks(float deltaTime)
    {
        _IgnoredTaskTimer += deltaTime;

        if (_IgnoredTaskTimer < _IgnoredTaskRetryTime)
        {
            return;
        }

        _IgnoredTaskTimer = 0f;
        ignoredTasks.Clear();
    }
    public void AssignTask(Task task)
    {
        task.worker = this;
        taskList.Add(task);
    }
    public void ReleaseTasks()
    {
        // Copied, as cancelling removes tasks from the list. Jobs also cancel their active haul
        foreach (Task task in new List<Task>(taskList))
        {
            task.CancelTask(true);
        }

        if (activeTask != null)
        {
            activeTask.CancelTask(true);
        }
    }
    public void StartPathRequest(PathRequest request)
    {
        PathRequest = request;
        _LastPathRequest = request;
    }
    public void CompletePathRequest(Path_AStar path)
    {
        PathRequest = null;
        pathFinder = path;
        SetDestination(path.destination);
    }
    public void CancelPath()
    {
        PathRequest = null;
        pathFinder = null;
    }
    // Uses the original target, as destinationTile may only be next to it
    private void RequestNewPath()
    {
        pathFinder = null;
        PathRequestHandler.RequestPath(this, _LastPathRequest.Destination, _LastPathRequest.AcceptNeighbours);
    }
    public void SetActiveTask(Task task, bool requeue)
    {
        if (taskList.Contains(task))
        {
            taskList.Remove(task);
        }

        if(requeue == true)
        {
            activeTask.RemoveTaskCompleteCallback(EndTask);
            taskList.Add(activeTask);
        }

        activeTask = task;
        activeTask.AddTaskCompleteCallback(EndTask);

        activeTask.InitTask(this);
    }
    void TraversePath(float deltaTime)
    {
        if (pathFinder == null)
        {
            if (currentTile != nextTile)
            {
                Move(deltaTime);
            }

            return;
        }

        if (nextTile == currentTile)
        {
            Tile dequeuedTile = pathFinder.DequeueNextTile();

            if (dequeuedTile == null)
            {
                pathFinder = null;

                if(currentTile != destinationTile)
                {
                    RequestNewPath();
                }

                return;
            }

            nextTile = dequeuedTile;
        }

        if (nextTile.IsAccessible() == Accessibility.IMPASSABLE)
        {
            nextTile = currentTile;
            RequestNewPath();
            return;
        }

        if (nextTile.IsAccessible() == Accessibility.DELAYED)
        {
            return;
        }

        Move(deltaTime);
    }

    void Move(float deltaTime)
    {
        if(currentTile == null || nextTile == null)
        {
            return;
        }

        float distToTravel = Mathf.Sqrt(Mathf.Pow(currentTile.x - nextTile.x, 2) + Mathf.Pow(currentTile.y - nextTile.y, 2));

        float distThisFrame = movementSpeed * deltaTime;

        float percentageThisFrame = distThisFrame / distToTravel;

        movementPercentage += percentageThisFrame;

        if (movementPercentage >= 1)
        {
            currentTile = nextTile;
            movementPercentage = 0;

            if (destinationTile == currentTile)
            {
                pathFinder = null;
                return;
            }
        }

        if (characterUpdateCallback != null)
        {
            characterUpdateCallback(this);
        }
    }
    public void DropInventory()
    {
        InventoryManager.DropInventory(inventory, currentTile);
    }
    public void SetDestination(Tile tile)
    {
        destinationTile = tile;
    }
    public void AddCharacterUpdate(Action<CharacterController> callback)
    {
        characterUpdateCallback += callback;
    }
    public void RemoveCharacterUpdate(Action<CharacterController> callback)
    {
        characterUpdateCallback -= callback;
    }

    public void CancelTask(Task task)
    {
        taskList.Remove(task);
        task.RemoveTaskCompleteCallback(EndTask);

        if (activeTask == null)
        {
            return;
        }

        if (activeTask == task)
        {
            activeTask = null;
            CancelPath();
            return;
        }

        // The active task may be a haul for the cancelled job
        if (activeTask.ParentTask == task)
        {
            Task childTask = activeTask;

            activeTask = null;
            CancelPath();
            childTask.CancelTask(false);
        }
    }
    // Requeues the active job and ignores it for now. Hauls fail the job they belong to
    public void FailActiveTask()
    {
        if (activeTask == null)
        {
            return;
        }

        Task failedTask = activeTask.ParentTask != null ? activeTask.ParentTask : activeTask;
        failedTask.CancelTask(true, true);
    }
    public void EndTask(Task task)
    {
        if(activeTask == task)
        {
            activeTask = null;
            return;
        }

        Debug.Log("Ending Wrong Task");
    }
}