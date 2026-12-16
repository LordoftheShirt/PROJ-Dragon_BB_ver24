using StarterAssets;
using System;
using UnityEngine;

public class SleepAnimation : MonoBehaviour
{
    public static Action OnSleep { get; set; }
    public static Action OnAwaken { get; set; }

    [SerializeField] private CanvasGroup sleepAnimationGroup;
    [SerializeField] private float sleepAnimationSpeed;

    private float sleepAnimationTime;
    private bool inAnimation = false;
    private bool sleeping = false;

    private Action OnSleepAction;

    public void Sleep(Action action)
    {
        if (sleeping) return;

        //godmode on - so player cant die during the animation
        PlayerMeter.GodMode = true;
        ReferenceManager.Instance.player.GetComponent<Interactor>().enabled = false;
        ReferenceManager.Instance.player.GetComponent<FirstPersonController>().enabled = false;
        ReferenceManager.Instance.player.GetComponent<CharacterController>().enabled = false;

        OnSleepAction = action;

        sleepAnimationTime = 0;
        inAnimation = true;
        sleeping = true;
        sleepAnimationGroup.alpha = 0.5f;

        if (Hotbar.SelectedSlot.HasValue)
            Hotbar.Instance.SetSelectedSlot(null, false);

        OnSleep?.Invoke();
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
                OnAwaken?.Invoke();
                //godmode off
                PlayerMeter.GodMode = false;
                ReferenceManager.Instance.player.GetComponent<CharacterController>().enabled = true;
                ReferenceManager.Instance.player.GetComponent<FirstPersonController>().enabled = true;
                ReferenceManager.Instance.player.GetComponent<Interactor>().enabled = true;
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
