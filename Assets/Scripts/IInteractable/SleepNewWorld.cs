using System;
using UnityEngine;
using UnityEngine.UI;

public class SleepNewWorld : MonoBehaviour, IInteractable
{
    [SerializeField] private CanvasGroup sleepAnimationGroup;
    [SerializeField] private float sleepAnimationSpeed;

    private float sleepAnimationTime;
    private bool inAnimation = false;
    private bool sleeping = false;

    private bool isSleepingAtHome = true;

    public void Interact()
    {
        if(isSleepingAtHome)
        {
            HomeSleep();
        }
        else
        {
            // tent-sleep logic could go here; FixedUpdate would primarily need editing.
        }
    }

    private void FixedUpdate()
    {
        if (!inAnimation)
            return;

        sleepAnimationTime += Time.fixedDeltaTime;

        if(sleeping)
        {
            if(ContinueFadeInOrOut(true))
            {
                sleepAnimationTime = 0;
                sleeping = false;
                ReferenceManager.Instance.gameManager.IncreaseDay();
                ReferenceManager.Instance.gameManager.ResetWorld();
            }
        }
        else
        {
            if(ContinueFadeInOrOut(false))            
                inAnimation = false;            
        }
    }

    private bool ContinueFadeInOrOut(bool fadeIn)
    {
        if(fadeIn)
            sleepAnimationGroup.alpha = (sleepAnimationTime / sleepAnimationSpeed);
        else
            sleepAnimationGroup.alpha = 1 - (sleepAnimationTime / sleepAnimationSpeed);
        return sleepAnimationTime >= sleepAnimationSpeed; //returns true when done with animation
    }

    public string GetDescription()
    {
        return "Sleep (Generate New World)";
    }

    public void HomeSleep()
    {
        if (sleeping) return;

        gameObject.GetComponent<SquashAndStretch>().Animate();
        sleepAnimationTime = 0;
        inAnimation = true;
        sleeping = true;
        sleepAnimationGroup.alpha = 0.5f;

        if (BuildingPlacer.Instance != null)
        {
            BuildingPlacer.Instance.ResetBuildings();
        }

        if (Hotbar.SelectedSlot.HasValue)
            Hotbar.Instance.SetSelectedSlot(null, false);
    }
}
