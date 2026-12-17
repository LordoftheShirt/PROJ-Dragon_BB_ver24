using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class VignetteEffectTracker : MonoBehaviour
{
    [SerializeField] private RectTransform firstColdThreshold;
    [SerializeField] private RectTransform midColdThreshold;
    [SerializeField] private RectTransform lastColdThreshold;
    [SerializeField] private RectTransform healthThreshold;

    [SerializeField] private RectTransform healthBar;
    [SerializeField] private RectTransform coldBar;

    private float previousMaxHealth = 0;

    private void Start()
    {
        if (firstColdThreshold != null)
        {
            firstColdThreshold.gameObject.SetActive(true);
        }
        if (midColdThreshold != null)
        {
            midColdThreshold.gameObject.SetActive(true);
        }
        if (lastColdThreshold != null)
        {
            lastColdThreshold.gameObject.SetActive(true);
        }

        if (healthThreshold != null)
        {
            //healthThreshold.gameObject.SetActive(true);

        }
    }

    // make this simply a start later once testing is done.
    void FixedUpdate()
    {
        if (previousMaxHealth != PlayerMeter.Instance.GetMaxHealth())
        {
            /*
            if (healthBar != null)
            {
                if (healthThreshold != null)
                {
                    MoveThresholdIndicator(PlayerMeter.Instance.DamagePercent, healthBar, healthThreshold);
                }
            }*/


            if (coldBar != null)
            {
                if (firstColdThreshold != null)
                {
                    MoveThresholdIndicator(PlayerMeter.Instance.FirstFreezePercent, coldBar, firstColdThreshold);
                }

                if (midColdThreshold != null)
                {
                    MoveThresholdIndicator(PlayerMeter.Instance.MidFreezePercent, coldBar, midColdThreshold);
                }

                if (lastColdThreshold != null)
                {
                    MoveThresholdIndicator(PlayerMeter.Instance.LastFreezePercent, coldBar, lastColdThreshold);
                }

            }

            previousMaxHealth = PlayerMeter.Instance.GetMaxHealth();
        }
    }

    void MoveThresholdIndicator(float playerMeterData, RectTransform bar, RectTransform indicator)
    {
        Rect barRect = bar.rect;

        float percent = Mathf.Clamp01(playerMeterData);
        float localX = Mathf.Lerp(barRect.xMin, barRect.xMax, percent);
        float localY = barRect.yMin;

        localX = Mathf.Round(localX);
        localY = Mathf.Round(localY);

        Vector3 localPos = new Vector3(localX, localY, 0f);
        indicator.transform.position = bar.TransformPoint(localPos);
    }
}
