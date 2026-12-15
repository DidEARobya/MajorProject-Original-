using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HaulTask : Task
{
    Tile storageTile;

    Action<Task> gatherCompleteCallback;

    bool isGathering = true;

    private readonly Task _ParentTask;
    private int _ReservedItems;
    private int _ReservedSpace;

    public override Task ParentTask => _ParentTask;
    protected override bool OccupiesTile => false;

    public HaulTask(Tile _tile, Action<Task> _taskCompleteCallback, Tile _storageTile, Action<Task> _gatherCompleteCallback, int amount, RequirementTask parentTask = null) : base(_tile, _taskCompleteCallback, TaskType.HAULING, false)
    {
        storageTile = _storageTile;
        gatherCompleteCallback = _gatherCompleteCallback;
        _ParentTask = parentTask;

        _ReservedItems = amount;
        tile.inventory.queriedAmount += amount;

        // Job sites hold their own materials, only storage needs space reserved
        if (parentTask == null)
        {
            _ReservedSpace = amount;
            storageTile.inventory.toBeStored += amount;
        }
    }
    public override void InitTask(CharacterController character)
    {
        base.InitTask(character);
        PathRequestHandler.RequestPath(worker, tile, true);
    }
    public override void DoWork(float workTime)
    {
        taskTime -= workTime * worker.workSpeed;

        if (taskTime > 0)
        {
            return;
        }

        if (isGathering == true)
        {
            isGathering = false;
            taskTime = 1;

            ReleaseItems();
            gatherCompleteCallback(this);

            PathRequestHandler.RequestPath(worker, storageTile, true);
            return;
        }

        ReleaseSpace();
        CompleteTask();
    }
    // Hauls are created on demand, so they are always discarded instead of requeued
    public override void CancelTask(bool isCancelled, bool toIgnore = false)
    {
        ReleaseItems();
        ReleaseSpace();

        if (worker != null && isGathering == false && worker.inventory.item != null)
        {
            worker.DropInventory();
        }

        base.CancelTask(false);
    }
    private void ReleaseItems()
    {
        tile.inventory.queriedAmount = Mathf.Max(0, tile.inventory.queriedAmount - _ReservedItems);
        _ReservedItems = 0;
    }
    private void ReleaseSpace()
    {
        storageTile.inventory.toBeStored = Mathf.Max(0, storageTile.inventory.toBeStored - _ReservedSpace);
        _ReservedSpace = 0;
    }
}
