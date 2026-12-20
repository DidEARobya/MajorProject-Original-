using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DestroyTask : Task
{
    Color colour;
    SpriteRenderer spriteRenderer;

    public static event Action<Tile, bool> FloorDestroyMarked;

    public DestroyTask(Tile _tile, Action<Task> _taskCompleteCallback, TaskType type, bool _isFloor, float targetDurability) : base(_tile, _taskCompleteCallback, type, _isFloor, targetDurability)
    {
        if(isFloor == true)
        {
            RaiseFloorDestroyMarked(tile, true);
            return;
        }

        spriteRenderer = tile.installedObject.gameObject.GetComponent<SpriteRenderer>();
        colour = spriteRenderer.color;

        Color _colour = colour;
        _colour.r = 1f;
        _colour.g = 0f;
        _colour.b = 0f;

        spriteRenderer.color = _colour;
    }
    static void RaiseFloorDestroyMarked(Tile tile, bool isMarked)
    {
        if (FloorDestroyMarked == null)
        {
            return;
        }

        FloorDestroyMarked(tile, isMarked);
    }
    public override void InitTask(CharacterController character)
    {
        base.InitTask(character);
        PathRequestHandler.RequestPath(worker, tile, true);
    }
    public override void DoWork(float workTime)
    {
        base.DoWork(workTime);

        if (taskTime <= 0)
        {
            if (isFloor == true)
            {
                RaiseFloorDestroyMarked(tile, false);
            }
        }
    }
    public override void CancelTask(bool isCancelled, bool toIgnore = false)
    {
        if (isCancelled == false)
        {
            if (isFloor == true)
            {
                RaiseFloorDestroyMarked(tile, false);
            }
            else if(spriteRenderer == null)
            {
                Debug.Log("Invalid Sprite Renderer");
            }
            else
            {
                spriteRenderer.color = colour;
            }
        }

        base.CancelTask(isCancelled, toIgnore);
    }
}
