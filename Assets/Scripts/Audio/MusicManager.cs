using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[LoadOnInit]
public class MusicManager : SingletonPersistent<MusicManager>
{
    public static bool IsPlaying
    {
        get
        {
            if (Instance == null) return false;
            EventInstance i = Instance._currentlyPlaying;
            if (!i.isValid()) return false;

            i.getPlaybackState(out var state);
            return state != PLAYBACK_STATE.STOPPED;
        }
    }
    private FMOD.Studio.System _studioSystem => RuntimeManager.StudioSystem;

    private static Dictionary<string, EventReference> _nameToEvent = new();
    private static List<EventReference> _expeditionSongs = new();
    private static int _expeditionSongsCount;
    private static Queue<EventReference> _expeditionQueue = new();
    private static EventReference _lastExpeditionSongPlayed;

    [SerializeField] private EventReference[] songs;
    private EventInstance _currentlyPlaying;

    private void Start()
    {
        _nameToEvent.Clear();
        _expeditionSongs.Clear();
        _expeditionSongsCount = 0;

        foreach (var song in songs)
        {
            if (song.IsNull) continue;

            string name = song.Path.ToLower();
            int lastSlash = name.LastIndexOf('/');
            name = lastSlash >= 0 ? name.Substring(lastSlash + 1) : name;

            if (name.StartsWith("music_"))
            {
                name = name.Substring(6);
            }

            if (name.StartsWith("expedition"))
            {
                _expeditionSongs.Add(song);
                _expeditionSongsCount++;
            }

            _nameToEvent.Add(name, song);
        }

        _studioSystem.setParameterByName("MusicStyle", 0);

        TerrainManager.OnCurrentBiomeChanged += OnBiomeChanged;
    }

    private void OnDestroy()
    {
        TerrainManager.OnCurrentBiomeChanged -= OnBiomeChanged;
    }

    private void OnBiomeChanged(Biome biome)
    {
        _studioSystem.setParameterByName("MusicStyle", biome.musicStyle);
    }

    public static EventReference GetSong(string name)
    {
        name = name.ToLower();

        if (_nameToEvent.TryGetValue(name, out EventReference reference))
        {
            return reference;
        }

        return default;
    }

    public static void PlaySong(string name, EVENT_CALLBACK onStopped = null) => PlaySong(GetSong(name), onStopped);
    public static void PlaySong(EventReference reference, EVENT_CALLBACK onStopped = null)
    {
        if (reference.IsNull) return;
        if (Instance == null) return;
        Instance.PlaySongLocal(reference, onStopped);
    }
    public static void StopSong()
    {
        if (Instance == null) return;
        Instance.StopSongLocal();
    }

    public static void PlayExpeditionSong(EVENT_CALLBACK onStopped = null)
    {
        if (Instance == null) return;

        if (_expeditionQueue.Count <= 0)
        {
            RefillQueue();
        }

        EventReference @event = _expeditionQueue.Dequeue();
        _lastExpeditionSongPlayed = @event;
        Instance.PlaySongLocal(@event, onStopped);
    }

    private void PlaySongLocal(EventReference reference, EVENT_CALLBACK onStopped = null)
    {
        StopSongLocal();

        Debug.Log("playing song " + reference.Path);

        _currentlyPlaying = RuntimeManager.CreateInstance(reference);
        if (onStopped != null)
        {
            _currentlyPlaying.setCallback(onStopped, EVENT_CALLBACK_TYPE.DESTROYED | EVENT_CALLBACK_TYPE.STOPPED);
        }
        _currentlyPlaying.start();
    }

    private void StopSongLocal()
    {
        if (_currentlyPlaying.isValid())
        {
            _currentlyPlaying.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            _currentlyPlaying.release();
            _currentlyPlaying.clearHandle();
        }
    }

    private static void RefillQueue()
    {
        List<EventReference> pool = new List<EventReference>(_expeditionSongs);

        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        // Avoid playing the exact same song twice across a reshuffle boundary
        if (pool.Count > 1 && pool[0].Path == _lastExpeditionSongPlayed.Path)
        {
            (pool[0], pool[pool.Count - 1]) = (pool[pool.Count - 1], pool[0]);
        }

        foreach (EventReference @event in pool)
        {
            _expeditionQueue.Enqueue(@event);
        }
    }
}
