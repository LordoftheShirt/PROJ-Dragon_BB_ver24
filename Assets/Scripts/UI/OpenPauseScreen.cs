using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenPauseScreen : MonoBehaviour
{
    private float currentTimeScale;
    [SerializeField] private GameObject pauseScreen;

    private InputAction pauseAction;

    private void Awake()
    {
        pauseAction = InputSystem.actions["CloseCrafting"];
    }

    private void OnEnable()
    {
        pauseAction.performed += OnPausePressed;
    }

    private void OnDisable()
    {
        pauseAction.performed -= OnPausePressed;
    }
    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (pauseScreen == null)
            return;

        if (CraftingUI.Instance.IsOpen)
            return;

        if(!pauseScreen.activeSelf)
        {
            pauseScreen.SetActive(true);
            InputMapManager.Instance.DisablePlayerMap();

            currentTimeScale = Time.timeScale;
            Time.timeScale = 0;
        }
        else
        {
            pauseScreen.SetActive(false);
            InputMapManager.Instance.EnablePlayerMap();
            Time.timeScale = currentTimeScale;
        }
    }

}
