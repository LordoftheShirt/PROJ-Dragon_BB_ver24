using System;
using UnityEngine;


public enum TaskEventType
{
    MapCrafted = 0,
    RecipePinned = 1,
    ChestUsed = 2,
    UpgradedSpeedAndResistance = 3,
    CraftedCampfire = 4,
    FindPOI = 5,
    ExplorePastForest = 6,
    FindElectronics = 7,
    FindCrystals = 8,
    UnlockStationLocation = 9,
    PastForcefield = 10,
    Escape = 11,
}


[CreateAssetMenu(fileName = "NewTask", menuName = "Tasks/Task")]
public class TaskData : ScriptableObject
{
    public string Title;
    [TextArea] public string Description;
    public int TargetAmount = 1;
    public TaskEventType eventType;
    public Sprite Icon;
    private int currentProgress;
    public bool IsCompleted { get; private set; }
    public event Action OnTaskCompleted;
    public event Action<int, int> OnProgressUpdated;

    public void StartListening()
    {
        currentProgress = 0;
        TaskEventBus.Subscribe(eventType, OnEventTriggered);
    }

    public void StopListening()
    {
        TaskEventBus.Unsubscribe(eventType, OnEventTriggered);
    }

    private void OnEventTriggered(int amount)
    {
        if (IsCompleted) return;

        currentProgress = Mathf.Min(currentProgress + amount, TargetAmount);
        OnProgressUpdated?.Invoke(currentProgress, TargetAmount);

        if (currentProgress >= TargetAmount)
        {
            IsCompleted = true;
            StopListening();
            OnTaskCompleted?.Invoke();
        }
    }
}
