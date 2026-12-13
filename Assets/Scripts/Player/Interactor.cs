using QuickOutline;
using TMPro;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

interface IInteractable
{
    public string OnboardingAnimation { get { return null; } }

    public bool HasInteracted
    {
        get { return true; }
        set{}
    }
    public void Interact();

    public string GetDescription();
}

// A raycast you place on the camera; it looks for IInteractable objects.
public class Interactor : MonoBehaviour
{
    [Header("Essential")]
    [SerializeField] private float interactRange = 5f;

    // UI Text pop up
    [Header("Non-essential, for UI display only")]
    [SerializeField] private GameObject interactionUI;
    [SerializeField] private TextMeshProUGUI interactionText;

    //UI onboarding
    [SerializeField] private GameObject onboardingUI;
    [SerializeField] private Animator onboardingAnimator;

    private Transform interactorSource;
    private InputAction interactAction;
    private IInteractable currentInteractable;
    private Collider currentCollider;
    private IInteractable oldInteractable;
    private Collider oldCollider;

    private void Awake()
    {
        interactAction = InputSystem.actions["Interact"];
    }

    void Start()
    {
        interactorSource = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(interactorSource.position, interactorSource.forward * interactRange, Color.green);

        Ray interactRay = new Ray(interactorSource.position, interactorSource.forward);
        if (Physics.Raycast(interactRay, out RaycastHit hitInfo, interactRange) && hitInfo.collider.TryGetComponent(out IInteractable interactable))
        {
            currentInteractable = interactable;
            currentCollider = hitInfo.collider;

            // Visual.
            TextPopUp(true);
            OnboardingPopUp(true);
        }
        else
        {
            currentInteractable = null;
            currentCollider = null;

            TextPopUp(false);
            OnboardingPopUp(false);
        }

        if (oldInteractable != currentInteractable)
        {
            if (oldCollider != null)
            {
                foreach (var outline in oldCollider.GetComponentsInChildren<Outline>())
                {
                    outline.enabled = false;
                }
            }
            if (currentCollider != null)
            {
                foreach (var outline in currentCollider.GetComponentsInChildren<Outline>())
                {
                    outline.enabled = true;
                }
            }
            oldInteractable = currentInteractable;
            oldCollider = currentCollider;
        }
    }

    private void TextPopUp(bool active)
    {
        if (interactionUI != null && interactionText != null)
        {
            interactionUI.SetActive(active);
            if (active)
            {
                interactionText.text = currentInteractable.GetDescription();
            }
        }
    }

    private void OnboardingPopUp(bool active)
    {
        float time = active == true ? 1f : -1.5f;

        if (onboardingUI != null && onboardingAnimator != null)
        {
            if (currentInteractable != null && currentInteractable.HasInteracted)
                return;

            onboardingAnimator.SetFloat("Speed", time);

            if(active)
            {
                if(onboardingAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1)
                {
                    //pause
                    onboardingAnimator.SetFloat("Speed", 0);
                }
                if(!onboardingAnimator.GetBool("IsPlaying"))
                {
                    onboardingAnimator.Play(currentInteractable.OnboardingAnimation, 0, 0);
                    onboardingAnimator.SetBool("IsPlaying", active);
                }
            }


            if(onboardingAnimator.GetBool("IsPlaying") && onboardingAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0)
            {
                onboardingAnimator.SetBool("IsPlaying", active);
            }

            

        }
    }

    // inputmanager later?
    private void OnInteractPressed(InputAction.CallbackContext context)
    {
        //Debug.Log("Interact Pressed");

        if (currentInteractable != null)
        {
            currentInteractable.Interact();
            currentInteractable.HasInteracted = true;
        }
    }

    private void OnEnable()
    {
        interactAction.performed += OnInteractPressed;
    }

    private void OnDisable()
    {
        interactAction.performed -= OnInteractPressed;
    }

    public void SetInteractRange(float range)
    {
        interactRange = range;
    }
}
