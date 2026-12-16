using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUIBlueprint : CustomButton
{
    public Blueprint Blueprint
    {
        get => _blueprint;
        set
        {
            _blueprint = value;
            icon.sprite = _blueprint.Result == null ? null : _blueprint.Result.Icon;
            
            UpdateState();
            UpdateStateVisuals();
        }
    }
    private Blueprint _blueprint;

    public UIState State { get; private set; }

    public bool HasClickedOn { get; set; }

    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private GameObject highlight; 

    [Space]
    [SerializeField] private Image bg;
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = Color.white;
    [SerializeField] private Color unavailableColor = Color.white;
    private bool _useUnavailableColor = false;

    [Space]
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private GameObject questionMarkIcon;

    private bool _isSelected;
    private CraftingUI _craftingUI;

    protected override void Awake()
    {
        base.Awake();

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        _craftingUI = GetComponentInParent<CraftingUI>(true);
        //SetSelectedVisuals(false, true);

        _craftingUI.Inspector.OnCraft += OnCraft;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        _craftingUI.Inspector.OnCraft -= OnCraft;
    }

    protected override void OnClick()
    {
        base.OnClick();

        if (UIHighlighter.UsingNavigation)
        {
            _craftingUI.Inspector.CraftButton.Select();
        }
        else
        {
            SetBlueprint();
        }
    }

    private void SetBlueprint()
    {
        _craftingUI.SelectedCraftingUIBlueprint = this;

        if (!HasClickedOn)
        {
            UpdateState();

            if (State == UIState.Normal)
            {
                HasClickedOn = true;
                UpdateStateVisuals();
            }
        }
    }

    public void UpdateState()
    {
        Inventory inv = Inventory.Instance;

        if (_blueprint == null || !inv.HasBlueprint(_blueprint))
        {
            State = UIState.Unknown;
            return;
        }

        Item item = _blueprint.Result;
        bool hasItem = inv.HasItem(_blueprint.Result);

        if (item != null && !item.Consumable && !hasItem && !_blueprint.FufillsItemRequirements())
        {
            State = UIState.Locked;
            return;
        }

        State = UIState.Normal;
    }

    public void UpdateStateVisuals()
    {
        // Set name
        switch (State)
        {
            default:
            case UIState.Normal:
            case UIState.Locked:
                nameText.text = _blueprint.Result == null ? _blueprint.name : _blueprint.Result.Name;
                break;

            case UIState.Unknown:
                nameText.text = "Unknown";
                break;
        }

        switch (State)
        {
            default:
            case UIState.Normal:
                icon.gameObject.SetActive(true);
                lockIcon.SetActive(false);
                questionMarkIcon.SetActive(false);

                if (_blueprint.Result != null && !_blueprint.Result.Consumable && Inventory.Instance.HasItem(_blueprint.Result))
                {
                    statusText.text = "Crafted";
                    _useUnavailableColor = true;
                }
                else if (_blueprint.AtMaxStack())
                {
                    statusText.text = "Capacity reached";
                    _useUnavailableColor = false;
                }
                else if (_blueprint.CanCraft())
                {
                    statusText.text = "Craftable";
                    _useUnavailableColor = false;
                }
                else
                {
                    statusText.text = "Available";
                    _useUnavailableColor = false;
                }

                highlight.SetActive(!HasClickedOn);
                break;

            case UIState.Locked:
                icon.gameObject.SetActive(false);
                lockIcon.SetActive(true);
                questionMarkIcon.SetActive(false);

                statusText.text = "Locked";
                _useUnavailableColor = true;

                highlight.SetActive(false);
                break;

            case UIState.Unknown:
                icon.gameObject.SetActive(false);
                lockIcon.SetActive(false);
                questionMarkIcon.SetActive(true);

                statusText.text = "Blueprint Missing";
                _useUnavailableColor = true;

                highlight.SetActive(false);
                break;
        }
    }

    public void SetSelectedVisuals(bool selected, bool instant = false)
    {
        _isSelected = selected;
        Color col = selected ? selectedColor : (_useUnavailableColor ? unavailableColor : unselectedColor);

        bg.DOKill();

        if (instant)
        {
            bg.color = col;
            return;
        }

        bg.DOColor(col, 0.1f).SetUpdate(true);
    }

    private void OnCraft()
    {
        UpdateState();
        UpdateStateVisuals();
        SetSelectedVisuals(_isSelected);
    }

    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        switch (state)
        {
            case SelectionState.Selected:
                if (UIHighlighter.UsingNavigation)
                {
                    SetBlueprint();
                }
                break;
        }
    }

    public enum UIState
    {
        Normal,
        /// <summary>
        /// Locked in this case, means that the player is missing item requirements for the blueprint
        /// </summary>
        Locked,
        /// <summary>
        /// Unknown in this case means that the blueprint is locked in the Inventory script. Not to be confused with the other Locked state in this enum
        /// </summary>
        Unknown,
    }
}
