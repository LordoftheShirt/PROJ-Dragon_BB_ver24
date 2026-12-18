using System;
using UnityEngine;
using QuickOutline;
using FMODUnity;

public class Bed : MonoBehaviour, IInteractable
{
    public string OnboardingAnimation { get { return "OnboardingCardBed"; } }
    private bool hasInteracted;

    public bool HasInteracted
    {
        get { return hasInteracted; }
        set { hasInteracted = value; }
    }

    public bool CanSleep => (_dayNightManager.DayDuration - _dayNightManager.DayTimer) > timeUntilSleepy;

    [SerializeField] private float timeUntilSleepy;
    [SerializeField] private EventReference goToSleepSfx;
    private DayNightManager _dayNightManager;
    private Outline _outline;

    private void Start()
    {
        _dayNightManager = ReferenceManager.Instance.dayNightManager;
        _outline = GetComponentInChildren<Outline>(true);
    }

    public void Interact()
    {
        if (!CanSleep) return;

        RuntimeManager.PlayOneShot(goToSleepSfx);
        hasInteracted = true;
        gameObject.GetComponent<SquashAndStretch>().Animate();
        ReferenceManager.Instance.sleepAnimation.Sleep(HomeSleep);
    }

    public string GetDescription()
    {
        return CanSleep ? "Sleep" : "Sleep (I'm not tired yet...)";
    }

    public Color? GetTextColor() => GetColor();
    public Color GetColor()
    {
        return CanSleep ? Color.white : Color.red;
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

    private void Update()
    {
        _outline.OutlineColor = GetColor();
    }
}
