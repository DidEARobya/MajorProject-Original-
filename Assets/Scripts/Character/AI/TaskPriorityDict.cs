using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum TaskType
{
    CONSTRUCTION,
    MINING,
    AGRICULTURE,
    HAULING
}
public enum PriorityLevel
{
    ONE, 
    TWO, 
    THREE, 
    FOUR
}
public class TaskPriorityDict
{
    CharacterController owner;
    public List<PriorityLevel> levelList = new List<PriorityLevel>();

    public void Init(CharacterController character)
    {
        owner = character;

        levelList.Add(PriorityLevel.ONE);
        levelList.Add(PriorityLevel.ONE);
        levelList.Add(PriorityLevel.ONE);
        levelList.Add(PriorityLevel.ONE);
    }
}
