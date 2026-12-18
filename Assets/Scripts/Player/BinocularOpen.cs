using FMODUnity;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerCameraModifier))]
public class BinocularOpen : MonoBehaviour
{
    [SerializeField] private Sprite binocularsIcon;
    [SerializeField] private float zoomedSensitivty = 0.2f;
    [SerializeField] private EventReference zoomInSfx;
    [SerializeField] private EventReference zoomOutSfx;
    private float originalSensitivity = 1.0f;
    private PlayerCameraModifier playerCamMod;
    private InputAction binocularsAction;

    public bool IsSetToTuggle = false;

    public bool IsUnlocked { get; private set; } = false;
    private bool _promptOpen;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        binocularsAction = InputSystem.actions["OpenBinoculars"];
        playerCamMod = GetComponent<PlayerCameraModifier>();
    }

    private void Start()
    {
        UpdateOriginalSensitivty();
    }


    private void OnEnable()
    {
        binocularsAction.started += OnBinocularsPressed;
        binocularsAction.canceled += OnBinocularsPressed;
    }

    private void OnDisable()
    {
        binocularsAction.started -= OnBinocularsPressed;
        binocularsAction.canceled -= OnBinocularsPressed;
    }

    private void OnBinocularsPressed(InputAction.CallbackContext context)
    {
        if (!IsUnlocked)
            return;

        if (IsSetToTuggle && !context.started)
            return;

        if (FirstPersonController.Instance == null)
            return;


        if (playerCamMod.zoomedIn)
        {
            playerCamMod.zoomedIn = false;
            FirstPersonController.Instance.RotationSpeed = originalSensitivity;
            BinocularsOverlay.Instance.Disappear();

            RuntimeManager.PlayOneShot(zoomOutSfx);
        }
        else
        {
            playerCamMod.zoomedIn = true;
            FirstPersonController.Instance.RotationSpeed = zoomedSensitivty;
            BinocularsOverlay.Instance.Appear();
            RuntimeManager.PlayOneShot(zoomInSfx);

            if (_promptOpen)
            {
                _promptOpen = false;
                AdditionalButtonPrompt.Disappear();
            }
        }


     

    }

    public void UpdateOriginalSensitivty()
    {
        if (FirstPersonController.Instance != null)
            originalSensitivity = FirstPersonController.Instance.RotationSpeed;
    }

    public void Unlock()
    {
        if (IsUnlocked) return;
        IsUnlocked = true;

        AdditionalButtonPrompt.Appear(binocularsIcon, (IsSetToTuggle ? "Press" : "Hold") + " Q to use the binoculars");
        _promptOpen = true;
    }
}
