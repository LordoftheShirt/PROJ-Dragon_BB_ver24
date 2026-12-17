using System;
using UnityEngine;


public enum TaskEventType
{
    CraftedMap = 0,
    RecipePinned = 1,
    ChestUsed = 2,
    CraftedFirstSpeedAndResistance = 3,
    CraftedCampfire = 4,
    FindPOI = 5,
    AllBlueprints = 6,
    FindElectronics = 7,
    FindCrystals = 8,
    CraftRangeFinderAndSignalReciever = 9,
    CraftedChargerShield = 10,
    Escape = 11,
    CraftFlag = 12,
    CraftResourceScanner = 13,
    CraftCompass = 14,
    FindWood = 15,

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
        IsCompleted = false;
        TaskEventBus.Subscribe(eventType, OnEventTriggered);
    }

    public void StopListening()
    {
        TaskEventBus.Unsubscribe(eventType, OnEventTriggered);
    }

    private void OnEventTriggered(int amount)
    {
        //Debug.Log("updated!");
        if (IsCompleted) return;
        //Debug.Log("active.");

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
