using System;
using UnityEngine;
using UnityEngine.UI;

public class Bed : MonoBehaviour, IInteractable
{
    public string OnboardingAnimation { get { return "OnboardingCardBed"; } }
    private bool hasInteracted;

    public bool HasInteracted
    {
        get { return hasInteracted; }
        set { hasInteracted = value; }
    }

    public void Interact()
    {
        hasInteracted = true;
        gameObject.GetComponent<SquashAndStretch>().Animate();
        ReferenceManager.Instance.sleepAnimation.Sleep(HomeSleep);
    }

    public string GetDescription()
    {
        return "Sleep (Generate New World)";
    }

    public void HomeSleep()
    {
        if (BuildingPlacer.Instance != null)
        {
            BuildingPlacer.Instance.ResetBuildings();
        }
        VideoManager.PlayNightVideo();
        GameManager.IncreaseDay();
        ReferenceManager.Instance.gameManager.ResetWorld();
    }


}
