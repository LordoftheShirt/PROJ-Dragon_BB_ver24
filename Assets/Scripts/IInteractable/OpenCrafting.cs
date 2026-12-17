using StarterAssets;
using UnityEngine;
using UnityEngine.Events;

public class OpenCrafting : MonoBehaviour, IInteractable
{
    public string OnboardingAnimation { get { return "OnboardingCardCraftingTable"; } }
    private bool hasInteracted;
    public bool HasInteracted
    {
        get { return hasInteracted; }
        set { hasInteracted = value; }
    }
    public void Interact()
    {
        hasInteracted = true;
        //gameObject.GetComponent<SquashAndStretch>().Animate();
        InputMapManager.Instance.DisablePlayerMap();

        // Open crafting Menu here.
        CraftingUI.Instance.Open();
    }

    public string GetDescription()
    {
        return "Craft";
    }
}
