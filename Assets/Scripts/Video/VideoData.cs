using FMODUnity;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "New Video Data", menuName ="Custom/Video Data")]
public class VideoData : ScriptableObject
{
    public VideoClip Video => video;
    public EventReference Audio => audio;
    public Color BackgroundColor => backgroundColor;

    [SerializeField] private VideoClip video;
    [SerializeField] private EventReference audio;
    [SerializeField] private Color backgroundColor = Color.black;
}
