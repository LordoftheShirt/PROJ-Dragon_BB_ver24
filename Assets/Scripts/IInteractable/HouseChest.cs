using DebugTools;
using DG.Tweening;
using Outline = QuickOutline.Outline;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using FMODUnity;

public class HouseChest : MonoBehaviour, IInteractable, IComponentDebugGUI
{
    [SerializeField] private Transform chestRoof;
    [SerializeField] private Transform ui;
    [SerializeField] private ResourceUISlot resourceUISlot;
    private ResourceUISlot[] _resourceUISlots;
    [Header("SFX")]
    [SerializeField] private EventReference openSfx;
    [SerializeField] private EventReference closeSfx;
    [SerializeField] private EventReference iconClickSfx;
    [SerializeField] private EventReference iconSlideSfx;
    [SerializeField] private EventReference iconPopSfx;

    private PlayerUI _playerUI;
    private Inventory _inventory;
    private Canvas _canvas;
    private Outline _outline;
    private CanvasScaler _canvasScaler;
    private Collider _collider;

    private bool _puttingResources;
    private Vector2 _actualScreenPos;
    private Vector2 _screenPos;
    private bool _onScreen;

    public string OnboardingAnimation { get { return "OnboardingCardChest"; } }
    private bool hasInteracted;
    public bool HasInteracted
    {
        get { return hasInteracted; }
        set { hasInteracted = value; }
    }

    public bool UIOpen
    {
        get => _uiOpen;
        set
        {
            if (_uiOpen == value) return;
            _uiOpen = value;

            ui.DOKill();
            ui.gameObject.SetActive(true);

            if (value)
            {
                ui.DOScaleX(_uiOpenSize, 0.75f).SetEase(Ease.OutExpo);
            }
            else
            {
                ui.DOScaleX(0, 0.3f).SetEase(Ease.InSine).onComplete = () => ui.gameObject.SetActive(false);
            }
        }
    }
    private bool _uiOpen;
    private float _uiOpenSize;
    private bool _selected;

    private bool _hasResources;

    private Camera _camera;
    private int _resourceTypesLength;

    private void Awake()
    {
        ResourceType[] types = ResourceTypeUtil.GetAllResourceTypes();
        _resourceTypesLength = types.Length;
        _resourceUISlots = new ResourceUISlot[_resourceTypesLength];

        for (int i = 0; i < _resourceTypesLength; i++)
        {
            var slot = Instantiate(resourceUISlot, resourceUISlot.transform.parent);
            slot.Type = types[i];
            _resourceUISlots[i] = slot;
        }

        resourceUISlot.gameObject.SetActive(false);

        _uiOpenSize = ui.localScale.x;
        ui.localScale = new(0, ui.localScale.y, ui.localScale.z);
        ui.gameObject.SetActive(false);
    }

    private void Start()
    {
        _playerUI = PlayerUI.Instance;
        _inventory = Inventory.Instance;
        _canvas = _playerUI.GetComponentInParent<Canvas>(true);
        _canvasScaler = _playerUI.GetComponentInParent<CanvasScaler>(true);
        _outline = GetComponentInChildren<Outline>(true);
        _collider = GetComponentInChildren<Collider>(true);

        Inventory.OnResourceTemporaryChanged += OnResourceTemporaryChanged;
    }

    private void OnDestroy()
    {
        Inventory.OnResourceTemporaryChanged -= OnResourceTemporaryChanged;
    }

    private void OnResourceTemporaryChanged(ResourceType type, int count, int change)
    {
        UpdateHasResources();
    }
    private void UpdateHasResources()
    {
        _hasResources = false;
        ResourceType[] types = ResourceTypeUtil.GetAllResourceTypes();

        foreach (var type in types)
        {
            int amount = _inventory.GetResourceTemporary(type);

            if (amount > 0)
            {
                _hasResources = true;
                return;
            }
        }
    }

    public void Interact()
    {
        if (_puttingResources) return;

        TaskEventBus.Publish(TaskEventType.ChestUsed);
        StartCoroutine(Coroutine());
    }

    private IEnumerator Coroutine()
    {
        if (!_hasResources)
        {
            // NO RESOURCES TO PUT INTO CHEST
            yield break;
        }

        foreach (var slot in _resourceUISlots)
        {
            slot.enabled = false;
        }

        List<RectTransform> rects = new();
        int amount = 0;

        foreach (var slot in _playerUI.ResourceUISlots)
        {
            if (_inventory.GetResourceTemporary(slot.Type) > 0)
            {
                rects.Add(slot.CreateCloneWithAnim());
                amount++;
            }
        }

        var clickSfxInstance = RuntimeManager.CreateInstance(iconClickSfx);
        clickSfxInstance.setParameterByName("Amount", amount);
        clickSfxInstance.start();
        clickSfxInstance.release();

        _puttingResources = true;
        hasInteracted = true;

        _inventory.ConvertTemporaryResourcesToPermanent();

        chestRoof.DOKill();
        chestRoof.DOLocalRotateQuaternion(Quaternion.Euler(-180, 0, 0), 1).SetEase(Ease.OutSine).SetUpdate(true);

        RuntimeManager.PlayOneShot(openSfx, transform.position);

        yield return new WaitForSecondsRealtime(0.5f);

        foreach (RectTransform rect in rects)
        {
            rect.DOKill();
        }

        int length = rects.Count;
        Vector3[] startPos = new Vector3[length];
        Quaternion[] startRot = new Quaternion[length];
        for (int i = 0; i < length; i++)
        {
            RectTransform rect = rects[i];
            startPos[i] = rect.localPosition;
            startRot[i] = rect.localRotation;
        }

        void Set(int i, float t, ref float time)
        {
            time = t;

            RectTransform rect = rects[i];
            rect.localPosition = Vector3.Lerp(startPos[i], _screenPos, t);
            rect.localRotation = Quaternion.Slerp(startRot[i], Quaternion.identity, t);

            rect.localScale = Vector2.Lerp(Vector2.one, Vector2.zero, Mathf.Max(0, t - 0.5f) * 2);
        }

        float delayBetween = 0.1f;
        float duration = 0.5f;
        for (int i = 0; i < length; i++)
        {
            float time = 0;
            int index = i;
            DOTween.To(() => time, (t) => Set(index, t, ref time), 1, duration).SetDelay(index * delayBetween).SetEase(Ease.InSine).SetUpdate(true)
                .OnStart(() => PlaySFX(iconSlideSfx, index))
                .OnComplete(() => PlaySFX(iconPopSfx, index));
        }

        yield return new WaitForSeconds(duration + delayBetween * (length - 1));

        chestRoof.DOLocalRotateQuaternion(Quaternion.Euler(-90, 0, 0), 1).SetEase(Ease.OutBounce);

        foreach (var slot in _resourceUISlots)
        {
            slot.enabled = true;
        }

        foreach (RectTransform rect in rects)
        {
            Destroy(rect.gameObject);
        }

        yield return new WaitForSeconds(0.3f);

        RuntimeManager.PlayOneShot(closeSfx, transform.position);

        _puttingResources = false;
    }

    public string GetDescription()
    {
        return _hasResources || _puttingResources ? "Store resources" : "Store resources (none on hand)";
    }

    public Color? GetTextColor() => GetColor();
    private Color GetColor() => _hasResources || _puttingResources ? Color.white : Color.red;

    public void Select() => _selected = true;
    public void Unselect() => _selected = false;

    private void Update()
    {
        if (_selected && !_puttingResources)
        {
            UIOpen = true;
        }
        else
        {
            UIOpen = false;
        }

        if (ui.gameObject.activeInHierarchy)
        {
            if (_camera == null) _camera = Camera.main;

            ui.transform.rotation = _camera.transform.rotation;
        }

        _outline.OutlineColor = GetColor();
    }

    private void LateUpdate()
    {
        if (!_puttingResources) return;

        Camera cam = Camera.main;

        _onScreen = IsVisibleFrom(_collider.bounds, cam);

        if (!_onScreen) return;

        Vector2 pos = cam.WorldToViewportPoint(transform.position);

        Vector2 halfScreenSize = _canvasScaler.referenceResolution / 2f;
        _actualScreenPos = new(
            Mathf.LerpUnclamped(-halfScreenSize.x, halfScreenSize.x, pos.x),
            Mathf.LerpUnclamped(-halfScreenSize.y, halfScreenSize.y, pos.y)
            );

        _screenPos = Vector2.Lerp(_screenPos, _actualScreenPos, 25 * Time.unscaledDeltaTime);
    }

    public bool IsVisibleFrom(Bounds bounds, Camera camera)
    {
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
        return GeometryUtility.TestPlanesAABB(planes, bounds);
    }

    private void PlaySFX(EventReference e, int index)
    {
        var i = RuntimeManager.CreateInstance(e);
        i.setParameterByName("Pitch", (float)index / (float)_resourceTypesLength);
        i.start();
        i.release();
    }

    public void OnDebugGUI()
    {
        using (new DisableGUIScope(true))
        {
            DebugGUI.Property("V", Camera.main.WorldToViewportPoint(transform.position));
            DebugGUI.Property("S", Camera.main.WorldToScreenPoint(transform.position));
        }
    }
}
