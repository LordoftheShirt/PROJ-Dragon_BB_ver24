using DebugTools;
using FMODUnity;
using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMeter : Singleton<PlayerMeter>
{
    public static bool GodMode { get; set; } = false;

    private float maxWarmth = 100f;
    private float maxHealth = 100f;
    private float currentWarmth;
    private float currentHealth;

    private float coldDamageTimer = 0;
    private float maxDamageWeightTimer = 0;
    private float healthAtTickStart;
    private float healthAfterTick;


    [Header("Health loss with each tick  - MAX HP: 100")]
    [SerializeField] private float HealthDecayRate = 10f;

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

    [Header("Heat Vignette")]
    [SerializeField] private float heatWeightRestValue = 0.8f;
    [SerializeField] private float heatPeakWeight = 1.0f;

    [Header("Freeze Vignette")]
    [SerializeField] private float lastFreezeBarPercent = 0.15f;
    [SerializeField] private float lastFreezeFreezeBarWeight = 1.0f;
    [SerializeField] private float midFreezeBarPercent = 0.35f;
    [SerializeField] private float midFreezeFreezeBarWeight = 0.7f;
    [SerializeField] private float firstFreezeBarPercent = 0.5f;
    [SerializeField] private float firstFreezeFreezeBarWeight = 0.45f;
    private float previousFreezeWeight = 1;

    public float LastFreezePercent => lastFreezeBarPercent;
    public float MidFreezePercent => midFreezeBarPercent;
    public float FirstFreezePercent => firstFreezeBarPercent;
    //public float DamagePercent => damageBarPercent;

    [Header("Damage Vignette")]
    [SerializeField] private float damagePeakWeight = 1.0f;
    //[SerializeField] private float damageBarPercent = 0.25f;
    //[SerializeField] private float damageWeightRestValue = 0.8f;
    [SerializeField] private float maxDamageVignetteInterval = 0.2f;


    [Header("Vignette Transition Speeds")]
    [SerializeField] private float heatBuildupSpeed = 2.5f;
    [SerializeField] private float heatDecaySpeed = 0.8f;
    [SerializeField] private float freezeBuildupSpeed = 0.8f;
    [SerializeField] private float freezeDecaySpeed = 2.5f;
    [SerializeField] private float damageBuildupSpeed = 4f;
    [SerializeField] private float damageDecaySpeed = 2f;

    private float freezeCurrentLinearWeight = 0f;
    private float heatCurrentLinearWeight = 0f;
    private float damageCurrentLinearWeight = 0f;
    private float previousWarmth = 0f;

    [Header("SFX - har skapat metoder för deras oneshot logik at placeras in i, och så borde det funka.")]
    [SerializeField] private EventReference damageSFX;
    [SerializeField] private EventReference walkedIntoHeatZoneSFX;
    [SerializeField] private EventReference freezingLittleSFX;
    [SerializeField] private EventReference freezingSomeSFX;
    [SerializeField] private EventReference freezingCriticalSFX;

    public event Action<bool> OnStoppedFreezing;

    private bool isFreezing = true;
    public bool IsFreezing
    {
        get => isFreezing;
        set
        {
            if (isFreezing != value)
            {
                isFreezing = value;
                OnStoppedFreezing?.Invoke(isFreezing);
            }
        }

    }
    private float playerFallSpeed = 0;
    private bool WasGrounded = true;
    [Header("Fall damage - Max surface angle.")]
    [SerializeField] private float minFloorNormalY = 0.9f;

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
        if (GodMode || VideoManager.InCutscene)
        {
            return;
        }

        if (currentHealth <= 0)
        {
            Die();
        }

        if (isFreezing)
        {
            Decay();
        }
        else
        {
            HealthRegen();
            coldDamageTimer = coldDamageInterval;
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

        if(damageEffect != null)
            UpdateHealthVignette();

        previousWarmth = currentWarmth;

        RuntimeManager.StudioSystem.setParameterByName("Health", Mathf.Clamp01(currentHealth / maxHealth));
        RuntimeManager.StudioSystem.setParameterByName("FreezingAmount", 1 - Mathf.Clamp01(currentWarmth / maxWarmth));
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

        
        if (maxDamageWeightTimer > 0)
        {
            targetWeight = damagePeakWeight;
            maxDamageWeightTimer -= Time.fixedDeltaTime;
        } 
        /*else if (currentHealth <= maxHealth * damageBarPercent)
        {
            targetWeight = damageWeightRestValue;
        } */
        else
        {
            targetWeight = 0;
        }


        float activeSpeed = (targetWeight > damageCurrentLinearWeight) ? damageBuildupSpeed : damageDecaySpeed;

        damageCurrentLinearWeight = Mathf.MoveTowards(damageCurrentLinearWeight, targetWeight, activeSpeed * Time.fixedDeltaTime);

        damageEffect.weight = effectRate.Evaluate(damageCurrentLinearWeight);
        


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

        PlayFreezingSFX(targetWeight);
    }

    private void ManageFallDamage()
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
                        if (finalDamage > 0)
                        {
                            PlayDamageSFX();
                        }

                        Debug.Log($"FALL DAMAGE: {finalDamage} (Impact Speed: {impactSpeed:F1})");
                    }
                }
            }

            //playerFallSpeed = 0f;
        }

        WasGrounded = IsGrounded;
        playerFallSpeed = _firstPersonController.VerticalVelocity;
    }

    // only used for fall damage atm; wouldn't have fit with Decay.
    public void TakeDamage(float damage)
    {
        maxDamageWeightTimer = maxDamageVignetteInterval;

        if (GodMode || VideoManager.InCutscene) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
        }
    }

    public void IncreaseWarmth(float amount)
    {
        currentWarmth += amount;

        float max = GetMaxWarmthWithUpgrades();

        if (currentWarmth > max)
            currentWarmth = max;
    }


    private void Decay()
    {
        // when DecayRate is 1, it takes 100 seconds to go from 100 to 0. when DecayRate is 2, it takes 50 seconds. when DecayRate is 0.5, it takes 200 seconds.
        currentWarmth -= warmthDecayRate * Time.deltaTime;

        // Frost damage
        if (currentWarmth <= 0)
        {
            currentWarmth = 0;

            coldDamageTimer -= Time.deltaTime;

            if (coldDamageTimer <= 0)
            {
                maxDamageWeightTimer = maxDamageVignetteInterval;
                PlayDamageSFX();

                coldDamageTimer = coldDamageInterval; // Reset the timer

                healthAtTickStart = currentHealth;
                healthAfterTick = Mathf.Max(0, currentHealth - HealthDecayRate * coldDamageInterval);
            }

            float elapsedSinceLastTick = coldDamageInterval - coldDamageTimer;
            float slideProgress = Mathf.Clamp01(elapsedSinceLastTick / damageAnimationSlideDuration);

            float easedTime = 1f - Mathf.Pow(1f - slideProgress, 3);

            currentHealth = Mathf.Lerp(healthAtTickStart, healthAfterTick, easedTime);
            if (currentHealth <= 0.1f)
                currentHealth = 0;

        }
        else
        {
                HealthRegen();
        }
    }

    private void HealthRegen()
    {
        if (currentHealth < maxHealth)
            currentHealth += HealthRegenRate * Time.deltaTime;

        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        if (coldDamageTimer >= 0)
            coldDamageTimer -= Time.deltaTime;

        //Debug.Log(HealthRegenRate * Time.deltaTime);
    }

    public void ChangeWarmthDecayrate(float newRate)
    {
        //resetts decayrate
        warmthDecayRate = newRate;
    }

    public void Die()
    {
        if (GodMode || respawning) return;

        maxDamageWeightTimer = 99;
        respawning = true;
        ReferenceManager.Instance.sleepAnimation.Sleep(DieSleep);
        ReferenceManager.Instance.gameManager.ResetTemporaryResources();
    }

    private void DieSleep()
    {
        maxDamageWeightTimer = 0;
        ReferenceManager.Instance.gameManager.ResetWorld();
        VideoManager.PlayNightVideo();
        GameManager.IncreaseDay();
    }

    public void ResetMeter()
    {
        maxDamageWeightTimer = 0;
        respawning = false;
        currentWarmth = GetMaxWarmthWithUpgrades();
        previousWarmth = currentWarmth;

        currentHealth = maxHealth;
    }

    public float GetMaxWarmth() { return maxWarmth; }
    public float GetMaxWarmthWithUpgrades() { return maxWarmth + maxWarmth * _upgrades.ColdResistBoost; }
    public float GetMaxHealth() { return maxHealth; }
    public float GetCurrentWarmth() { return currentWarmth; }
    public float GetCurrentHealth() { return currentHealth; }

    [DebugCommand("Toggles God Mode (invincibility)", DisplayName = "GodMode")]
    public static void ToggleGodMode()
    {
        GodMode = !GodMode;
        Debug.Log("Turned GodMode " + (GodMode ? "on" : "off"));
    }


    private void OnEnable()
    {
        OnStoppedFreezing += PlayHeatSFX;
    }

    private void OnDisable()
    {
        OnStoppedFreezing -= PlayHeatSFX;
    }

    private void PlayDamageSFX()
    {
        if (currentHealth > 0)
        {
            // damageSFX oneshot; kallas både vid fall damage och vid cold damage.
            RuntimeManager.PlayOneShot(damageSFX);
        }
        else
        {
            // die?
        }
    }

    private void PlayHeatSFX(bool freezeBarMoving)
    {
        //Debug.Log("PlayHeatSFX called with freezeBarMoving: " + freezeBarMoving);
        if (!freezeBarMoving)
        {
            // oneshot: just walked into a heat radius, and is being warmed up. Kallas via event varje gång isFreezing bool ändras.
            //RuntimeManager.PlayOneShot(walkedIntoHeatZoneSFX);
        }
    }

    private void PlayFreezingSFX(float currentFreezeThreshold)
    {
        if (currentFreezeThreshold == firstFreezeFreezeBarWeight && previousFreezeWeight != firstFreezeFreezeBarWeight && previousFreezeWeight == 0)
        {
            //Debug.Log("FreezingLittle");

            //freezingLittleSFX
            // oneshot: just entered the first freeze bar threshold. The Player is freezing a little bit, but is not in danger.
            RuntimeManager.PlayOneShot(freezingLittleSFX);
        } 
        else if (currentFreezeThreshold == midFreezeFreezeBarWeight && previousFreezeWeight != midFreezeFreezeBarWeight && previousFreezeWeight == firstFreezeFreezeBarWeight)
        {
            //Debug.Log("FreezingSome");

            //freezingSomeSFX
            // oneshot: just entered the second freeze bar threshold. The Player is freezing, and is in danger.
            RuntimeManager.PlayOneShot(freezingSomeSFX);
        }
        else if (currentFreezeThreshold == lastFreezeFreezeBarWeight && previousFreezeWeight != lastFreezeFreezeBarWeight && previousFreezeWeight == midFreezeFreezeBarWeight)
        {
            //Debug.Log("FreezingCritical");

            //freezingCriticalSFX
            // oneshot: just entered the final freeze bar threshold. The Player is freezing, and is in critical danger; mere seconds away from taking damage.
            RuntimeManager.PlayOneShot(freezingCriticalSFX);
        }

        previousFreezeWeight = currentFreezeThreshold;
    }
}