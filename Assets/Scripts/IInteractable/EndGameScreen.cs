using DG.Tweening;
using UnityEngine;

public class EndGameScreen : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject endGameScreen;
    public void Interact()
    {
        if (endGameScreen != null)
        {
            endGameScreen.SetActive(true);
            InputMapManager.Instance.DisablePlayerMap();
        }
        else
        {
            //Debug.LogWarning("EndGameScreen: End game screen object is not assigned.");
        }
    }


    public string GetDescription()
    {
        return "Escape";
    }

}
