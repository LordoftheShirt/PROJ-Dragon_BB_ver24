using System;
using UnityEngine;

public class SleepAnimation : MonoBehaviour
{
    [SerializeField] private CanvasGroup sleepAnimationGroup;
    [SerializeField] private float sleepAnimationSpeed;

    private float sleepAnimationTime;
    private bool inAnimation = false;
    private bool sleeping = false;

    private Action OnSleepAction;

    public void Sleep(Action action)
    {
        if (sleeping) return;

        OnSleepAction = action;
        //godmode on - so player cant die during the animation
        PlayerMeter.GodMode = true;

        sleepAnimationTime = 0;
        inAnimation = true;
        sleeping = true;
        sleepAnimationGroup.alpha = 0.5f;

        if (Hotbar.SelectedSlot.HasValue)
            Hotbar.Instance.SetSelectedSlot(null, false);
    }


    private void FixedUpdate()
    {
        if (!inAnimation)
            return;

        sleepAnimationTime += Time.fixedDeltaTime;

        if (sleeping)
        {
            if (ContinueFadeInOrOut(true))
            {
                sleepAnimationTime = 0;
                sleeping = false;

                //inserts method to do after here
                OnSleepAction();
                //godmode off
                PlayerMeter.GodMode = false;
            }
        }
        else
        {
            if (ContinueFadeInOrOut(false))
                inAnimation = false;
        }
    }

    private bool ContinueFadeInOrOut(bool fadeIn)
    {
        if (fadeIn)
            sleepAnimationGroup.alpha = (sleepAnimationTime / sleepAnimationSpeed);
        else
            sleepAnimationGroup.alpha = 1 - (sleepAnimationTime / sleepAnimationSpeed);
        return sleepAnimationTime >= sleepAnimationSpeed; //returns true when done with animation
    }

}
