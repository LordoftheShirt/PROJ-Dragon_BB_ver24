using DebugTools;
using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMeter : MonoBehaviour
{
    public bool isFreezing { get; set; } = true;
    public static bool GodMode { get; set; } = false;

    private float maxWarmth = 100f;
    private float maxHealth = 100f;
    private float currentWarmth;
    private float currentHealth;

    private float coldDamageTimer = 0;
    private float healthAtTickStart;
    private float healthAfterTick;


    [Header("Health loss with each tick  - MAX HP: 100")]
    [SerializeField] private float HealthDecayRate =10f;

    [Header("Freeze Tick rate (seconds)")]
    [SerializeField] private float coldDamageInterval = 1f;
    [SerializeField] private float damageAnimationSlideDuration = 0.25f;
    [SerializeField] private float HealthRegenRate = 4;

    [Space]
    [Header("Fall Damage")]
    [SerializeField] private float fallDamageSpeedThreshhold = 12;
    [SerializeField] private float fallDamageMultiplier = 5;

    [Space]
    [Header("Post-Processing Effects (Optional)")]
    [SerializeField] private Volume damageEffect;
    [SerializeField] private Volume freezingEffect;
    [SerializeField] private Volume heatEffect;
    [SerializeField] private AnimationCurve effectRate;

    [Header("Vignette Settings")]
    [SerializeField] private float heatWeightRestValue = 0.8f;
    [SerializeField] private float heatPeakWeight = 1.0f;
    private float lastFreezeBarPercent = 0.15f;
    private float lastFreezeFreezeBarWeight = 1.0f;
    private float midFreezeBarPercent = 0.35f;
    private float midFreezeFreezeBarWeight = 0.7f;
    private float firstFreezeBarPercent = 0.5f;
    private float firstFreezeFreezeBarWeight = 0.45f;
    private float damageWeightRestValue = 0.8f;
    private float damagePeakWeight = 1.0f;

    [Header("Transition Speeds")]
    [SerializeField] private float heatBuildupSpeed = 2.5f;
    [SerializeField] private float heatDecaySpeed = 0.8f;
    private float freezeDecaySpeed = 2.5f;
    private float freezeBuildupSpeed = 0.8f;

    private float freezeCurrentLinearWeight = 0f;
    private float heatCurrentLinearWeight = 0f;
    private float previousWarmth = 0f;

    private float playerFallSpeed = 0;
    private bool WasGrounded = true;
    private float minFloorNormalY = 0.7f;

    private FirstPersonController _firstPersonController;
    private float warmthDecayRate;

    private PlayerUpgrades _upgrades;

    private bool respawning;


    void Start()
    {
        _firstPersonController = GetComponent<FirstPersonController>();
        _upgrades = PlayerUpgrades.Instance;
        ResetMeter();
    }

    // Update is called once per frame
    void Update()
    {
        if (!GodMode)
        {
            if (currentHealth <= 0)
            {
                Die();
            }

            if (isFreezing)
            {
                Decay();
            }
        }
    }

    private void LateUpdate()
    {
        ManageFallDamage();
    }

    private void FixedUpdate()
    {
        bool isWarming = currentWarmth > previousWarmth;

        if (heatEffect != null)
        {
            UpdateHeatVignette(isWarming);
        }

        if (freezingEffect != null)
            UpdateFreezeVignette(isWarming);

        if(damageEffect != null && 1 == 2)
            UpdateHealthVignette();

        previousWarmth = currentWarmth;
    }

    private void UpdateHeatVignette(bool isWarming)
    {
        float targetWeight = 0f;

        if (currentWarmth >= maxWarmth - 1f)
        {
            // Fully warmed: sink to and hold at rest value.
            targetWeight = heatWeightRestValue;
        }
        else if (isWarming)
        {
            // Warmth is actively rising.
            targetWeight = heatPeakWeight;
        }
        else
        {
            // Not warming and below max threshold: decrease
            targetWeight = 0f;
        }

        float activeSpeed = (targetWeight > heatCurrentLinearWeight) ? heatBuildupSpeed : heatDecaySpeed;

        heatCurrentLinearWeight = Mathf.MoveTowards(heatCurrentLinearWeight, targetWeight, activeSpeed * Time.fixedDeltaTime);

        heatEffect.weight = effectRate.Evaluate(heatCurrentLinearWeight);
    }

    private void UpdateHealthVignette()
    {
        float targetWeight = 0f;

        if (currentHealth <= 0.05f)
        {
            // Fully damaged: sink to and hold at rest value.
            targetWeight = damageWeightRestValue;
        }
        else if (currentHealth < maxHealth)
        {
            // Health is actively decreasing.
            targetWeight = damagePeakWeight;
        }
        else
        {
            // Not damaging and above min threshold: decrease
            targetWeight = 0f;
        }
    }

    private void UpdateFreezeVignette(bool isWarming)
    {

        float targetWeight = 0f;

        if (isWarming)
        {
            // If warming, reduce the freeze effect.
            targetWeight = 0f;
        }
        else if (currentWarmth <= maxWarmth * lastFreezeBarPercent)
        {
            // final freeze warning
            targetWeight = lastFreezeFreezeBarWeight;
        }
        else if (currentWarmth <= maxWarmth * midFreezeBarPercent)
        {
            // second freeze warning
            targetWeight = midFreezeFreezeBarWeight;
        }
        else if (currentWarmth <= maxWarmth * firstFreezeBarPercent)
        {
            // first freeze warning
            targetWeight = firstFreezeFreezeBarWeight;
        }
        else
        {
            // Unaffected.
            targetWeight = 0f;
        }

        float activeSpeed = (targetWeight > freezeCurrentLinearWeight) ? freezeBuildupSpeed : freezeDecaySpeed;
        freezeCurrentLinearWeight = Mathf.MoveTowards(freezeCurrentLinearWeight, targetWeight, activeSpeed * Time.fixedDeltaTime);

        freezingEffect.weight = effectRate.Evaluate(freezeCurrentLinearWeight);
    }

    public void ManageFallDamage()
    {
        bool IsGrounded = _firstPersonController.Grounded;

        if (!WasGrounded && IsGrounded)
        {
            Vector3 rayOrigin = transform.position + Vector3.up * 0.2f;
            int layerMask = ~(1 << gameObject.layer);

            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, 0.35f, layerMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.normal.y >= minFloorNormalY)
                {
                    float impactSpeed = -playerFallSpeed;

                    if (impactSpeed > fallDamageSpeedThreshhold)
                    {
                        float excessSpeed = impactSpeed - fallDamageSpeedThreshhold;
                        int finalDamage = Mathf.RoundToInt(excessSpeed * fallDamageMultiplier);

                        TakeDamage(finalDamage);

                        Debug.Log($"FALL DAMAGE: {finalDamage} (Impact Speed: {impactSpeed:F1})");
                    }
                }
            }

            //playerFallSpeed = 0f;
        }

        WasGrounded = IsGrounded;
        playerFallSpeed = _firstPersonController.VerticalVelocity;
    }

    public void TakeDamage(float damage)
    {
        if (GodMode) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
        }
    }

    public void IncreaseWarmth(float amount)
    {
        currentWarmth += amount;

        if (currentWarmth > maxWarmth)
            currentWarmth = maxWarmth;
    }


    void Decay()
    {
        float resistance = 1 + _upgrades.ColdResistBoost;

        // when DecayRate is 1, it takes 100 seconds to go from 100 to 0. when DecayRate is 2, it takes 50 seconds. when DecayRate is 0.5, it takes 200 seconds.
        currentWarmth -= warmthDecayRate / resistance * Time.deltaTime;

        // Frost damage
        if (currentWarmth <= 0)
        {
            currentWarmth = 0;

            coldDamageTimer -= Time.deltaTime;

            if (coldDamageTimer <= 0)
            {
                coldDamageTimer = coldDamageInterval; // Reset the timer

                healthAtTickStart = currentHealth;
                healthAfterTick = Mathf.Max(0, currentHealth - HealthDecayRate * coldDamageInterval);
            }

            float elapsedSinceLastTick = coldDamageInterval - coldDamageTimer;
            float slideProgress = Mathf.Clamp01(elapsedSinceLastTick / damageAnimationSlideDuration);

            float easedTime = 1f - Mathf.Pow(1f - slideProgress, 3);

            currentHealth = Mathf.Lerp(healthAtTickStart, healthAfterTick, easedTime);
            if (currentHealth <= 0.05f)
                currentHealth = 0;

        } else
        {
            if (currentHealth < maxHealth)
                currentHealth += HealthRegenRate * Time.deltaTime;

            if (coldDamageTimer >= 0)
                coldDamageTimer -= Time.deltaTime;
        }

    }



    public void ChangeWarmthDecayrate(float newRate)
    {
        //resetts decayrate
        warmthDecayRate = newRate;
    }

    public void Die()
    {
        if (GodMode || respawning) return;
        respawning = true;
        ReferenceManager.Instance.sleepNewWorld.HomeSleep();
        ReferenceManager.Instance.gameManager.ResetTemporaryResources();
    }

    public void ResetMeter()
    {
        respawning = false;
        currentWarmth = maxWarmth;
        previousWarmth = currentHealth;

        currentHealth = maxHealth;
    }

    public float GetMaxWarmth() { return maxWarmth; }
    public float GetMaxHealth() { return maxHealth; }
    public float GetCurrentWarmth() { return currentWarmth; }
    public float GetCurrentHealth() { return currentHealth; }

    [DebugCommand("Toggles God Mode (invincibility)", DisplayName = "GodMode")]
    public static void ToggleGodMode()
    {
        GodMode = !GodMode;
        Debug.Log("Turned GodMode " + (GodMode ? "on" : "off"));
    }
}