using System;
using UnityEngine;
using UnityEngine.UI;

public class Bed : MonoBehaviour, IInteractable
{
    public void Interact()
    {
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
        ReferenceManager.Instance.gameManager.IncreaseDay();
        ReferenceManager.Instance.gameManager.ResetWorld();
    }


}
