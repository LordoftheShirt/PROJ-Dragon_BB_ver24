using UnityEngine;

[LoadOnInit]
public class GroundTypeManager : SingletonPersistent<GroundTypeManager>
{
    public static int Index
    {
        get => _index.HasValue ? _index.Value : (Instance != null ? Instance.defaultGroundType : 0);
        set
        {
            if (_index.HasValue && _index.Value == value) return;

            _index = value;
            Instance._dirty = true;
        }
    }
    private static int? _index;
    private bool _dirty;

    [SerializeField] private int defaultGroundType;

    protected override void Awake()
    {
        base.Awake();

        UpdateFMOD();
    }

    public static void Set(int index)
    {
        if (Instance == null) return;
        Index = index;
    }

    public static void SetMetal()
    {
        Set(0);
    }
    public static void SetSnow()
    {
        Set(1);
    }
    public static void SetStone()
    {
        Set(2);
    }

    public static void SetDefault()
    {
        _index = null;
        Instance._dirty = true;
    }

    private static void UpdateFMOD()
    {
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("GroundType", Index);
    }

    private void LateUpdate()
    {
        if (_dirty)
        {
            _dirty = false;
            UpdateFMOD();
        }
    }
}
