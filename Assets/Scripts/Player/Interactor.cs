using QuickOutline;
using TMPro;
//using UnityEditor.Animations;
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
    public Color? GetTextColor() => null;

    public void Select() { }
    public void Unselect() { }
}

[DefaultExecutionOrder(1)]
// A raycast you place on the camera; it looks for IInteractable objects.
public class Interactor : Singleton<Interactor>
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

    private bool buildMode = false;

    protected override void Awake()
    {
        base.Awake();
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

            if (oldInteractable != null) oldInteractable.Unselect();

            oldInteractable = currentInteractable;
            oldCollider = currentCollider;

            if (currentInteractable != null) currentInteractable.Select();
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

                Color? color = currentInteractable.GetTextColor();
                interactionText.color = color.HasValue ? color.Value : Color.white;
            }
        }
    }

    private void OnboardingPopUp(bool active)
    {
        if (onboardingUI == null && onboardingAnimator == null)
            return;

        if (currentInteractable != null && currentInteractable.HasInteracted)
        {
            if(!onboardingAnimator.GetBool("IsPlaying"))
                return;
            onboardingAnimator.SetFloat("Speed", -1);
            if (onboardingAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0)
            {
                //stop playing animation
                onboardingAnimator.SetBool("IsPlaying", false);
            }
            return;
        }
            


        float time = active == true ? 1f : -1.5f;

        onboardingAnimator.SetFloat("Speed", time);

        if(active)
        {
            //if current animation is not the same as the one being hovered over
            if(onboardingAnimator.GetBool("IsPlaying") && !onboardingAnimator.GetCurrentAnimatorStateInfo(0).IsName(currentInteractable.OnboardingAnimation))
            {
                onboardingAnimator.SetFloat("Speed", -1);

                if(onboardingAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0)
                    onboardingAnimator.SetBool("IsPlaying", false);

                return;
            }


            //if reached end of loadup animation, but still hovering over interactable
            if(onboardingAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime > 1)
            {
                //pause
                onboardingAnimator.SetFloat("Speed", 0);
            }
            //if no animation is playing, and hovering over interactable
            if(!onboardingAnimator.GetBool("IsPlaying"))
            {
                //start playing animation
                onboardingAnimator.Play(currentInteractable.OnboardingAnimation, 0, 0);
                onboardingAnimator.SetBool("IsPlaying", true);
            }
        }

        //if playing animation and reached start of loadup animation (aka fully rewinded)
        if(onboardingAnimator.GetBool("IsPlaying") && onboardingAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < 0)
        {
            //stop playing animation
            onboardingAnimator.SetBool("IsPlaying", false);
        }

            

        
    }

    // inputmanager later?
    public void OnInteractPressed(InputAction.CallbackContext context)
    {
        //Debug.Log("Interact Pressed");

        if (VideoManager.InCutscene) return;

        if (currentInteractable != null && buildMode == false)
        {
            currentInteractable.Interact();
        }
    }

    private void SetBuildMode(bool active)
    {
        //Debug.Log("Ghost: " + active);
        buildMode = active;
    }

    private void OnEnable()
    {
        interactAction.performed += OnInteractPressed;

        if (BuildingPlacer.Instance != null)
            BuildingPlacer.Instance.OnGhostPresent += SetBuildMode;
    }

    private void OnDisable()
    {
        interactAction.performed -= OnInteractPressed;

        if (BuildingPlacer.Instance != null)
            BuildingPlacer.Instance.OnGhostPresent -= SetBuildMode;
    }

    public void SetInteractRange(float range)
    {
        interactRange = range;
    }
}
