using System.Collections;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour
{
    [SerializeField] private CanvasGroup lodingScreen;

    private int sceneToLoad = 0;
    private float fadeTime = 1;
    private float fadeTimer = 0;
    private float alpha;
    private bool fadeIn;
    private bool fadeing;


    private void FixedUpdate()
    {
        if (fadeing)
        {
            fadeTimer += Time.fixedDeltaTime;

            if (fadeIn)
                alpha = Mathf.Lerp(0, 1, fadeTimer / fadeTime);
            else
                alpha = Mathf.Lerp(1, 0, fadeTimer / fadeTime);

            lodingScreen.alpha = alpha;

            if (lodingScreen.alpha == 0)
                fadeing = false;
        }       
    }

    public void StartloadingScreen(int sceneIndex)
    {
        StartCoroutine(LoadingScreenAsync(sceneIndex));
    }

    IEnumerator LoadingScreenAsync(int sceneIndex)
    {
        AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(sceneIndex);

        while (!sceneLoad.isDone)
        {
            lodingScreen.alpha = sceneLoad.progress / 0.9f;
            yield return null;
        }
    }

    public void LodingScreeneFadeInOrOut(bool fadeIn)
    {
        this.fadeIn = fadeIn;
        fadeTimer = 0;
        fadeing = true;
    }
}
