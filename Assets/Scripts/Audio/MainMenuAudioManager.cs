using FMOD.Studio;
using FMODUnity;
using System;
using UnityEngine;

public class MainMenuAudioManager : MonoBehaviour
{
    [SerializeField] private EventReference ambience;
    private EventInstance _instance;

    private void Start()
    {
        RuntimeManager.StudioSystem.setParameterByName("InsideHouse", 0);

        _instance = RuntimeManager.CreateInstance(ambience);
        _instance.start();

        MainMenuButtons.OnLoadLevel += OnLoadLevel;

        MusicManager.PlaySong("MainMenu");
    }

    private void OnDestroy()
    {
        MainMenuButtons.OnLoadLevel -= OnLoadLevel;
    }

    private void OnLoadLevel()
    {
        if (_instance.isValid())
        {
            _instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            _instance.release();
            _instance.clearHandle();
        }

        MusicManager.StopSong();
    }
}
