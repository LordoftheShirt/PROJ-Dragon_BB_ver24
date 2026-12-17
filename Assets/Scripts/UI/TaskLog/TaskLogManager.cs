using FMODUnity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class TaskLogManager : Singleton<TaskLogManager>
{
    [SerializeField] private GameObject[] disableAfterFirstOpen;
    [Header("Data")]
    public TaskOrder TaskOrder;

    [Header("UI Spawning")]
    public CanvasGroup TaskLogCanvas;
    public TaskBoxUI TaskBoxPrefab;
    public RectTransform ContainerParent; // The UI panel holding the list
    public ScrollRect ScrollRect;
    public float PaddingY = 10f;

    [Header("Auto-Scroll Pages")]
    public int TasksPerPage = 4;
    public float ScrollDuration = 0.6f;
    public float DelayBeforeScroll = 1.0f;

    private readonly List<TaskBoxUI> spawnedBoxes = new();
    private int currentPageStartIndex = 0;

    [Header("Testing")]
    public bool IncrementTaskActivate = false;
    public bool ClearFirstPage = false;
    public bool ClearSecondPage = false;
    public TaskEventType IncrementTask;

    [Header("Relevant items")]
    [SerializeField] private Item mapItem;
    [SerializeField] private Item firstColdResistUpgrade;
    [SerializeField] private Item firstSpeedUpgrade;
    [SerializeField] private Item chargerShield;
    [SerializeField] private Item campfire;
    [SerializeField] private Item flag;
    [SerializeField] private Item signalReceiver;
    [SerializeField] private Item rangeFinder;
    [SerializeField] private Item compass;
    [SerializeField] private Item resourceScanner;

    [Header("SFX")]
    [SerializeField] private EventReference openSfx;
    [SerializeField] private EventReference closeSfx;

    private InputAction openLogAction;

    private bool lockInput = false;

    protected override void Awake()
    {
        base.Awake();

        openLogAction = InputSystem.actions["OpenTaskLog"];

        SpawnAllTasks();
        TaskLogCanvas.alpha = 0;
    }

    void Start()
    {
        //Debug.Log("Locked bps: " + Inventory.BlueprintsLocked.Count);

    }

    private void Update()
    {
        // all these are for testing.
        if (IncrementTaskActivate)
        {
            IncrementTaskActivate = false;
            TaskEventBus.Publish(IncrementTask);
        }

        if(ClearFirstPage)
        {
            ClearFirstPage = false;
            TaskEventBus.Publish(TaskEventType.CraftedMap);
            TaskEventBus.Publish(TaskEventType.ChestUsed);
            TaskEventBus.Publish(TaskEventType.RecipePinned);
            TaskEventBus.Publish(TaskEventType.CraftedFirstSpeedAndResistance);
            TaskEventBus.Publish(TaskEventType.CraftedFirstSpeedAndResistance);
        }

        if(ClearSecondPage)
        {
            ClearSecondPage = false;
            //TaskEventBus.Publish(TaskEventType.ExplorePastForest);
            TaskEventBus.Publish(TaskEventType.FindPOI);
            TaskEventBus.Publish(TaskEventType.CraftedCampfire);
            TaskEventBus.Publish(TaskEventType.FindElectronics);
            TaskEventBus.Publish(TaskEventType.FindElectronics);
            TaskEventBus.Publish(TaskEventType.FindElectronics);
        }
    }


    public void SpawnAllTasks()
    {
        float currentY = 0;

        foreach (TaskData task in TaskOrder.Tasks)
        {
            if (task == null) continue;

            //(all tasks listen at the same time)
            task.StartListening();

            task.OnTaskCompleted += HandleAnyTaskCompleted;

            TaskBoxUI newBox = Instantiate(TaskBoxPrefab, ContainerParent);
            newBox.Initialize(task);

            RectTransform boxRect = newBox.BoxRect;
            boxRect.anchoredPosition = new Vector2(boxRect.anchoredPosition.x, currentY);

            // Move down for the next box
            currentY -= (boxRect.rect.height + PaddingY);

            spawnedBoxes.Add(newBox);
        }

        float totalHeight = Mathf.Abs(currentY);
        ContainerParent.sizeDelta = new Vector2(ContainerParent.sizeDelta.x, totalHeight);

        Canvas.ForceUpdateCanvases();
        ContainerParent.anchoredPosition = Vector2.zero;
    }


    private void HandleAnyTaskCompleted()
    {
        // Check if every task in the current visible page of 4 is finished
        int pageEndIndex = Mathf.Min(currentPageStartIndex + TasksPerPage, TaskOrder.Tasks.Count);

        for (int i = currentPageStartIndex; i < pageEndIndex; i++)
        {
            if (TaskOrder.Tasks[i] != null && !(TaskOrder.Tasks[i].IsCompleted))
            {
                //Debug.Log("Task Still incomplete: " + TaskOrder.Tasks[i]);
                return; // At least one of the 4 is still incomplete, so wait
            }

        }

        //Debug.Log("All tasks complete!");
        // All in this page are done. Check if there is a next page to scroll to
        int nextPageStart = currentPageStartIndex + TasksPerPage;
        if (nextPageStart < spawnedBoxes.Count && TaskLogCanvas.alpha == 1)
        {
            //Debug.Log("Start coroutine");
            lockInput = true;
            currentPageStartIndex = nextPageStart;
            StartCoroutine(ScrollToBoxRoutine(currentPageStartIndex));
        }
    }

    private IEnumerator ScrollToBoxRoutine(int targetIndex)
    {
        yield return new WaitForSeconds(DelayBeforeScroll);

        RectTransform targetBox = spawnedBoxes[targetIndex].BoxRect;

        Debug.Log("targetIndex: " + targetIndex);

        float targetY = Mathf.Abs(targetBox.anchoredPosition.y);
        float maxScrollY = Mathf.Max(0f, ContainerParent.rect.height - ScrollRect.viewport.rect.height);
        //Debug.Log("targetY: " + targetY);
        //Debug.Log("MaxScroll: " + maxScrollY);

        Vector2 startPos = ContainerParent.anchoredPosition;
        Vector2 endPos = new Vector2(startPos.x, targetY);
        float elapsed = 0f;

        Debug.Log("Endpos: " + endPos);
        Debug.Log("Startpos: " + startPos);

        while (elapsed < ScrollDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / ScrollDuration);
            ContainerParent.anchoredPosition = Vector2.Lerp(startPos, endPos, t);

            //Debug.Log(containerParent.anchoredPosition);
            yield return null;
        }

        lockInput = false;
        ContainerParent.anchoredPosition = endPos;
        HandleAnyTaskCompleted();
    }

    private void OnDestroy()
    {
        // Clean up event listeners when leaving the scene or exiting Play Mode
        foreach (TaskData task in TaskOrder.Tasks)
        {
            if (task != null)
            {
                task.OnTaskCompleted -= HandleAnyTaskCompleted;
                task.StopListening();
            }
        }
    }

    private void OnEnable()
    {
        openLogAction.started += OnOpenLogPressed;
        Inventory.OnItemChanged += OnItemChanged;
    }

    private void OnDisable()
    {
        openLogAction.started -= OnOpenLogPressed;
        Inventory.OnItemChanged -= OnItemChanged;
    }

    private void OnItemChanged(Item item, int count, int change)
    {
        if (item == mapItem && change > 0)
        {
            TaskEventBus.Publish(TaskEventType.CraftedMap);
        }

        if (item == campfire && change > 0)
        {
            TaskEventBus.Publish(TaskEventType.CraftedCampfire);
        }

        if (item == flag && change > 0)
            TaskEventBus.Publish(TaskEventType.CraftFlag);

        if (item == compass && change > 0)
            TaskEventBus.Publish(TaskEventType.CraftCompass);

        if (item == firstColdResistUpgrade && change > 0)
        {
            TaskEventBus.Publish(TaskEventType.CraftedFirstSpeedAndResistance);
        }
        else if (item == firstSpeedUpgrade && change > 0)
        {
            TaskEventBus.Publish(TaskEventType.CraftedFirstSpeedAndResistance);
        }

        if (item == chargerShield && change > 0)
        {
            TaskEventBus.Publish(TaskEventType.CraftedChargerShield);
        }

        if (item == signalReceiver && change > 0)
        {
            TaskEventBus.Publish(TaskEventType.CraftRangeFinderAndSignalReciever);
        }
        else if (item == rangeFinder && change > 0)
            TaskEventBus.Publish(TaskEventType.CraftRangeFinderAndSignalReciever);

        if (item == resourceScanner && change > 0)
            TaskEventBus.Publish(TaskEventType.CraftResourceScanner);

    }

    private void OnOpenLogPressed(InputAction.CallbackContext obj)
    {
        if(!lockInput && !VideoManager.InCutscene)
            OpenLog();
    }

    private void OpenLog()
    {
        foreach (var o in disableAfterFirstOpen)
        {
            o.gameObject.SetActive(false);
        }
        if (TaskLogCanvas.alpha == 1)
        {

            RuntimeManager.PlayOneShot(closeSfx);

            TaskLogCanvas.alpha = 0;

        }
        else
        {

            RuntimeManager.PlayOneShot(openSfx);

            TaskLogCanvas.alpha = 1;
            foreach (TaskBoxUI box in spawnedBoxes)
            {
                if (box.TaskCompleted)
                    box.CompleteTaskAnimation();
            }

            HandleAnyTaskCompleted();
        }
    }
}
