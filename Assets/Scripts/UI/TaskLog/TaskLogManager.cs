using NUnit.Framework.Interfaces;
using System.Collections.Generic;
using UnityEngine;

public class TaskLogManager : MonoBehaviour
{
    public bool testing = false;

    [Header("Data")]
    public TaskOrder TaskOrder;

    [Header("UI Spawning")]
    public TaskBoxUI taskBoxPrefab;
    public RectTransform containerParent; // The UI panel holding the list
    public float paddingY = 10f;
    public float topPaddingY = 50f;

    private readonly List<TaskBoxUI> spawnedBoxes = new();

    private void Start()
    {
        //SpawnAllTasks();
    }

    private void Update()
    {
        if (testing)
        {
            testing = false;

            // 1. Destroy each existing task box (keep containerParent intact!)
            foreach (TaskBoxUI box in spawnedBoxes)
            {
                if (box != null)
                    Destroy(box.gameObject);
            }

            // 2. Empty the list so Count resets to 0
            spawnedBoxes.Clear();

            // 3. Immediately spawn the fresh boxes
            SpawnAllTasks();
        }
    }

    public void SpawnAllTasks()
    {
        float currentY = topPaddingY;

        foreach (TaskData task in TaskOrder.Tasks)
        {
            if (task == null) continue;

            // 1. Start listening immediately (all tasks listen at the same time)
            task.StartListening();

            // 2. Spawn the UI box inside the parent container
            TaskBoxUI newBox = Instantiate(taskBoxPrefab, containerParent);
            newBox.Initialize(task);

            // 3. Position along the Y axis using boxSize height + paddingY
            RectTransform boxRect = newBox.BoxRect;
            boxRect.anchoredPosition = new Vector2(boxRect.anchoredPosition.x, currentY);

            // Move down for the next box
            currentY -= (boxRect.rect.height + paddingY);

            spawnedBoxes.Add(newBox);
        }
    }

    private void OnDestroy()
    {
        // Clean up event listeners when leaving the scene or exiting Play Mode
        foreach (TaskData task in TaskOrder.Tasks)
        {
            if (task != null) task.StopListening();
        }
    }
}
