using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Task
{
    public Tile tile;
    protected float taskTime = 1;

    public TaskType taskType;
    public CharacterController worker;

    protected Action<Task> taskCompleteCallback;

    protected bool isFloor;

    // The job this task was created for, if any
    public virtual Task ParentTask => null;

    // True while the task is waiting for a search result
    public virtual bool IsWaiting => false;

    protected virtual bool OccupiesTile => true;

    public Task (Tile _tile, Action<Task> _taskCompleteCallback, TaskType type, bool _isFloor, float _taskTime = 1)
    {
        tile = _tile;
        taskTime = _taskTime;
        taskType = type;
        isFloor = _isFloor;

        if(tile != null && OccupiesTile == true)
        {
            tile.task = this;
            tile.isPendingTask = true;
        }

        taskCompleteCallback += _taskCompleteCallback;
    }
    public virtual void InitTask(CharacterController character)
    {
        worker = character;
    }
    public void AddTaskCompleteCallback(Action<Task> _taskCompleteCallback)
    {
        taskCompleteCallback += _taskCompleteCallback;
    }
    public void RemoveTaskCompleteCallback(Action<Task> _taskCompleteCallback)
    {
        taskCompleteCallback -= _taskCompleteCallback;
    }

    public virtual Task CheckTaskRequirements()
    {
        return null;
    }
    public virtual void DoWork(float workTime)
    {
        taskTime -= workTime * worker.workSpeed;

        if (taskTime <= 0)
        {
            CompleteTask();
        }
    }
    protected void CompleteTask()
    {
        // Cleared first, as the callbacks can queue a new task on this tile
        ClearTile();

        if (taskCompleteCallback != null)
        {
            taskCompleteCallback(this);
        }

        worker = null;
    }
    public virtual void CancelTask(bool isCancelled, bool toIgnore = false)
    {
        if (worker != null)
        {
            CharacterController previousWorker = worker;

            worker.CancelTask(this);
            worker = null;

            // Added last, as dropping items during the cancel clears the ignored tasks
            if (isCancelled == true && toIgnore == true)
            {
                previousWorker.ignoredTasks.Add(this);
            }
        }

        if (isCancelled == true)
        {
            GameManager.GetTaskManager().AddTask(this, taskType);
            return;
        }

        GameManager.GetTaskManager().RemoveTask(this, taskType);
        ClearTile();
    }
    private void ClearTile()
    {
        if (tile.task != this)
        {
            return;
        }

        tile.task = null;
        tile.isPendingTask = false;
    }
}
