using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    public void LoadLevel(int index)
    {
        Debug.Log("Loading: " + index);
        ReferenceManager.Instance.loadingScreen.StartloadingScreen(index);
    }

    public void Quit()
    {
        Application.Quit();
    }

}
