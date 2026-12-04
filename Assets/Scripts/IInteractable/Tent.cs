using DG.Tweening;
using QuickOutline;
using UnityEngine;

public class Tent : MonoBehaviour, IInteractable
{
    private bool hasInteracted = false;
    [SerializeField]
    Mesh usedMesh;

    private void UseTent()
    {
        ReferenceManager.Instance.gameManager.IncreaseDay();
        ReferenceManager.Instance.dayNightManager.Newday();
        ReferenceManager.Instance.playerMeter.ResetMeter();

        gameObject.GetComponent<MeshFilter>().sharedMesh = usedMesh;
        gameObject.GetComponent<MeshCollider>().sharedMesh = usedMesh;
        DeActivate();
    }

    private void DeActivate()
    {
        gameObject.GetComponent<Outline>().OutlineMode = Outline.Mode.OutlineHidden;
        Destroy(this);
    }

    public void Interact()
    {
        if (hasInteracted) return;
            hasInteracted = true;

        gameObject.GetComponent<SquashAndStretch>().Animate();
        ReferenceManager.Instance.sleepAnimation.Sleep(UseTent);
    }


    public string GetDescription()
    {
        return "Sleep";
    }
}
