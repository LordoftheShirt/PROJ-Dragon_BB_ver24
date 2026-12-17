using FMODUnity;
using UnityEngine;

[LoadOnInit]
public class ButtonSettings : SingletonPersistent<ButtonSettings>
{
    public EventReference ClickSFX => clickSFX;
    [SerializeField] private EventReference clickSFX;
    public EventReference SelectSFX => selectSFX;
    [SerializeField] private EventReference selectSFX;
}
