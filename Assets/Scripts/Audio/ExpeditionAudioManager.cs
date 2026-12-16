using FMOD;
using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class ExpeditionAudioManager : MonoBehaviour
{
    [SerializeField] private EventReference[] ambience;
    private EventInstance[] _ambienceInstances;
    private int _ambienceLength;
    private bool _inCutscene;
    private bool _sleeping;
    private bool _playingSong;
    private bool _playingAmbience;

    private IEnumerator Start()
    {
        _ambienceLength = ambience.Length;
        _ambienceInstances = new EventInstance[_ambienceLength];

        SleepAnimation.OnSleep += OnSleep;
        SleepAnimation.OnAwaken += OnAwaken;
        VideoManager.OnPlayVideo += OnPlayVideo;
        VideoManager.OnFinishVideo += OnFinishVideo;

        if (VideoManager.InCutscene) _inCutscene = true;

        yield return new WaitForSeconds(2);
        yield return new WaitWhile(() => _inCutscene);

        WaitForSeconds sec = new(0.2f);

        while (true)
        {
            if (!_inCutscene && !_sleeping)
            {
                PlayAmbience();

                if (!_playingSong || !MusicManager.IsPlaying)
                {
                    MusicManager.PlayExpeditionSong();
                    _playingSong = true;
                }
            }
            else
            {
                StopAmbience();

                if (_playingSong)
                {
                    MusicManager.StopSong();
                    _playingSong = false;
                }
            }

            yield return sec;
        }
    }

    private void OnSleep()
    {
        _sleeping = true;
    }

    private void OnAwaken()
    {
        _sleeping = false;
    }

    private void OnDestroy()
    {
        SleepAnimation.OnSleep -= OnSleep;
        SleepAnimation.OnAwaken -= OnAwaken;
        VideoManager.OnPlayVideo -= OnPlayVideo;
        VideoManager.OnFinishVideo -= OnFinishVideo;
    }

    private void OnPlayVideo(VideoData video, bool isCutscene)
    {
        if (isCutscene)
        {
            _inCutscene = true;
            MusicManager.StopSong();
            _playingSong = false;
        }
    }

    private void OnFinishVideo(VideoData video, bool isCutscene)
    {
        if (isCutscene)
        {
            _inCutscene = false;
            MusicManager.StopSong();
            _playingSong = false;
        }
    }

    private void PlayAmbience()
    {
        if (_playingAmbience) return;
        _playingAmbience = true;

        for (int i = 0; i < _ambienceLength; i++)
        {
            EventReference reference = ambience[i];
            var ambienceInstance = RuntimeManager.CreateInstance(reference);
            ambienceInstance.start();
            _ambienceInstances[i] = ambienceInstance;
        }
    }

    private void StopAmbience()
    {
        if (!_playingAmbience) return;
        _playingAmbience = false;

        for (int i = 0; i < _ambienceLength; i++)
        {
            var ambienceInstance = _ambienceInstances[i];
            if (ambienceInstance.isValid())
            {
                ambienceInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                ambienceInstance.release();
                ambienceInstance.clearHandle();
            }
        }
    }
}
