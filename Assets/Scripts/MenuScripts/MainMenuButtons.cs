using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour
{
    public static Action OnLoadLevel { get; set; }

    private GraphicRaycaster _raycaster;

    private void Start()
    {
        _raycaster = GetComponentInChildren<GraphicRaycaster>(true);
    }

    public void LoadLevel(int index)
    {
        OnLoadLevel?.Invoke();

        Debug.Log("Loading: " + index);
        ReferenceManager.Instance.loadingScreen.StartloadingScreen(index);

        EventSystem.current.SetSelectedGameObject(null);
        _raycaster.enabled = false;
    }

    public void Quit()
    {
        Application.Quit();

        _raycaster.enabled = false;
    }

}
