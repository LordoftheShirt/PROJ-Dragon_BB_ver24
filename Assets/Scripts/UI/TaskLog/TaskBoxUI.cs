using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskBoxUI : MonoBehaviour
{
    public Image Icon;
    public CanvasGroup TaskCompletedBox, TaskBox;
    public TextMeshProUGUI Title, Description, Status;

    public bool TaskCompleted = false;

    // Public property so TaskLogManager can read the height immediately upon spawning
    public RectTransform BoxRect => TaskBox.GetComponent<RectTransform>();

    private TaskData assignedTask;

    public void Initialize(TaskData taskData)
    {
        assignedTask = taskData;

        // Populate UI
        if (Icon != null && taskData.Icon != null) Icon.sprite = taskData.Icon;
        if (Title != null) Title.text = taskData.Title;
        if (Description != null) Description.text = taskData.Description;
        UpdateStatusText(0, taskData.TargetAmount);

        // Reset completion overlay alpha
        TaskCompletedBox.alpha = 0f;

        // Subscribe to the task's events
        assignedTask.OnTaskCompleted += HandleTaskComplete;
        assignedTask.OnProgressUpdated += UpdateStatusText;
    }

    private void UpdateStatusText(int current, int target)
    {
        if (Status != null)
            Status.text = $"{current}/{target}";
    }

    private void HandleTaskComplete()
    {
        TaskCompleted = true;
        if(TaskLogManager.Instance.taskLogManager.alpha == 1)
            CompleteTaskAnimation();
    }

    public IEnumerator FadeUI(float startAlpha, float targetAlpha, float duration, CanvasGroup canvasGroup)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / duration);
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    public void CompleteTaskAnimation()
    {
        float targetAlpha = 0.6f;

        if(TaskCompleted && TaskCompletedBox.alpha != targetAlpha)
            StartCoroutine(FadeUI(0f, targetAlpha, 1.5f, TaskCompletedBox));
    }

    private void OnDestroy()
    {
        if (assignedTask != null)
        {
            assignedTask.OnTaskCompleted -= HandleTaskComplete;
            assignedTask.OnProgressUpdated -= UpdateStatusText;
        }
    }
}

