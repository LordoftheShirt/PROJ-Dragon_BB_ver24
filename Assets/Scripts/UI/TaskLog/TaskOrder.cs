using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewTaskOrder", menuName = "Tasks/TaskOrder")]
public class TaskOrder : ScriptableObject
{
    public List<TaskData> Tasks = new List<TaskData>();
}
