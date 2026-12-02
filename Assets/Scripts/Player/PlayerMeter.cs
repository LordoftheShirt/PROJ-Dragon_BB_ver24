using DebugTools;
using StarterAssets;
using System;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerMeter : MonoBehaviour
{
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
    [SerializeField] private Volume damage;
    [SerializeField] private Volume freezing;
    [SerializeField] private Volume heat;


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

            Decay();

        }
    }

    private void LateUpdate()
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