using UnityEngine;


public class UIFreezeSpdIndicator : MonoBehaviour
{
    private DayNightManager dayNightManager;
    private TMPro.TextMeshProUGUI text;

    void Start()
    {
        dayNightManager = ReferenceManager.Instance.dayNightManager;
        text = GetComponent<TMPro.TextMeshProUGUI>();
    }


    void FixedUpdate()
    {
        if (text == null || dayNightManager == null)
            return;

        text.text = dayNightManager.ColdMultiplyer.ToString("F2") + "x";
    }
}
