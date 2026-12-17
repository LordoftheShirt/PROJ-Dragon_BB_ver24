using FMODUnity;
using FMOD.Studio;
using System;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections.Generic;
using DG.Tweening;
using DebugTools;
using UnityEngine.InputSystem;
using System.Collections;

public class VideoManager : StaticInstance<VideoManager>
{
    public static bool IsPlaying => Instance != null && Instance._isPlaying;
    public static bool InCutscene => Instance != null && IsPlaying && Instance._inCutscene;

    // Boolean is for if the video is a cutscene, as some videos (like the blueprint POI popups) should not be treated as a cutscene
    public static Action<VideoData, bool> OnPlayVideo { get; set; }
    public static Action<VideoData, bool> OnFinishVideo { get; set; }

    [SerializeField] private Image background;
    [SerializeField] private RawImage rawImage;
    [SerializeField] private RenderTexture renderTexture;

    [Space]
    [SerializeField] private VideoData introCutscene;
    [SerializeField] private List<VideoData> nightVideos;

    private AspectRatioFitter _aspectRatioFitter;
    private VideoPlayer _videoPlayer;
    private EventInstance _audioInstance;
    private bool _isPlaying;
    private bool _inCutscene;
    private float _fadeOut;

    private VideoData _currentVideo;

    protected override void Awake()
    {
        base.Awake();

        _aspectRatioFitter = GetComponentInChildren<AspectRatioFitter>(true);
        _videoPlayer = GetComponentInChildren<VideoPlayer>(true);
        _videoPlayer.loopPointReached += LoopPointReached;

        background.enabled = false;
        rawImage.enabled = false;
    }

    private void Start()
    {
        PlayIntroCutscene();
    }

    private void OnDestroy()
    {
        _videoPlayer.loopPointReached -= LoopPointReached;
    }

    private void LoopPointReached(VideoPlayer source)
    {
        if (source == _videoPlayer)
        {
            _isPlaying = false;
            UpdateIsPlaying();
            OnFinishVideo?.Invoke(_currentVideo, _inCutscene);
        }
    }

    private void UpdateIsPlaying()
    {
        background.DOKill();
        if (_isPlaying)
        {
            background.enabled = true;
            rawImage.enabled = true;
            rawImage.color = Color.white;
        }
        else if (_fadeOut > 0)
        {
            void FadeOut(Graphic g) => g.DOFade(0, _fadeOut).SetUpdate(true).onComplete = () => g.enabled = false;

            FadeOut(background);
            FadeOut(rawImage);
        }
        else
        {
            background.enabled = false;
            rawImage.enabled = false;
        }
    }

#if DEBUG
    private void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SkipVideo();
        }
    }
#endif

    public static void Play(VideoData data, bool isCutscene = false, float delay = 0, float fadeOut = 0, Color? backgroundColorOverride = null)
    {
        if (Instance == null) return;
        if (IsPlaying) Stop();
        Instance.PlayLocal(data, isCutscene, fadeOut, delay, backgroundColorOverride);
    }

    public static void Stop()
    {
        if (Instance == null) return;
        Instance.StopLocal();
    }

    [DebugCommand("Skips the currently playing video")]
    public static void SkipVideo() => Stop();

    private void PlayLocal(VideoData data, bool isCutscene = false, float delay = 0, float fadeOut = 0, Color? backgroundColorOverride = null)
    {
        background.color = backgroundColorOverride.HasValue ? backgroundColorOverride.Value : data.BackgroundColor;

        _currentVideo = data;
        var video = data.Video;

        _inCutscene = isCutscene;
        _isPlaying = true;
        _fadeOut = fadeOut;
        UpdateIsPlaying();

        renderTexture.Release();
        renderTexture.width = (int)video.width;
        renderTexture.height = (int)video.height;
        renderTexture.Create();

        _aspectRatioFitter.aspectRatio = (float)video.width / (float)video.height;

        _videoPlayer.clip = video;
        _videoPlayer.playbackSpeed = 1;

        if (!_videoPlayer.isPrepared)
        {
            _videoPlayer.Prepare();
        }

        OnPlayVideo?.Invoke(_currentVideo, _inCutscene);

        StartCoroutine(PlayDelay(delay));
    }

    private IEnumerator PlayDelay(float delay)
    {
        yield return null;

        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }
        if (!_videoPlayer.isPrepared)
        {
            yield return new WaitUntil(() => _videoPlayer.isPrepared);
        }

        PlayVideo();
    }

    private void PlayVideo()
    {
        var audio = _currentVideo.Audio;

        _videoPlayer.Play();

        Debug.Log("Playing video: " + _currentVideo.Video.name);

        if (!audio.IsNull)
        {
            _audioInstance = RuntimeManager.CreateInstance(audio);
            _audioInstance.start();
        }
    }

    private void StopLocal()
    {
        _isPlaying = false;
        _videoPlayer.Stop();
        StopAllCoroutines();

        if (_audioInstance.isValid())
        {
            _audioInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            _audioInstance.release();
            _audioInstance.clearHandle();
        }

        UpdateIsPlaying();
        OnFinishVideo?.Invoke(_currentVideo, _inCutscene);
    }

    public static void PlayIntroCutscene()
    {
        if (Instance == null) return;
        Instance.PlayIntroCutsceneLocal();
    }
    private void PlayIntroCutsceneLocal() => Play(introCutscene, true, 1, 1);

    public static void PlayNightVideo() => PlayNightVideo(GameManager.DayNumber - 1);
    public static void PlayNightVideo(int index)
    {
        if (Instance == null) return;
        Instance.PlayNightVideoLocal(index);
    }
    public void PlayNightVideoLocal(int index)
    {
        if (index < 0 || index > nightVideos.Count-1) return;
        VideoData data = nightVideos[index];
        Play(data, true, 1, 1);
    }

    [DebugCommand("Plays the intro cutscene video", DisplayName = "PlayIntroCutscene")]
    public static void PlayIntroCutsceneDebug() => PlayIntroCutscene();
    [DebugCommand("Plays a night video", DisplayName = "PlayNightVideo")]
    public static void PlayNightVideoDebug(int index) => PlayNightVideo(index - 1);
}
