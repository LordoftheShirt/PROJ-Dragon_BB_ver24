using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CraftingUIBlueprint : CustomButton
{
    public Blueprint Blueprint
    {
        get => _blueprint;
        set
        {
            _blueprint = value;
            nameText.text = _blueprint.Result == null ? _blueprint.name : _blueprint.Result.Name;
            icon.sprite = _blueprint.Result == null ? null : _blueprint.Result.Icon;
            statusText.text = "Available";
        }
    }
    private Blueprint _blueprint;

    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;

    [Space]
    [SerializeField] private Image bg;
    [SerializeField] private Color selectedColor = Color.white;
    [SerializeField] private Color unselectedColor = Color.white;

    private CraftingUI _craftingUI;

    protected override void Awake()
    {
        base.Awake();

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        _craftingUI = GetComponentInParent<CraftingUI>(true);
        SetState(false, true);
    }

    protected override void OnClick()
    {
        base.OnClick();

        if (UIHighlighter.UsingNavigation)
        {
            _craftingUI.CraftButton.Select();
        }
        else
        {
            SetBlueprint();
        }
    }

    private void SetBlueprint()
    {
        _craftingUI.SelectedCraftingUIBlueprint = this;
    }

    public void SetState(bool selected, bool instant = false)
    {
        Color col = selected ? selectedColor : unselectedColor;

        bg.DOKill();

        if (instant)
        {
            bg.color = col;
            return;
        }

        bg.DOColor(col, 0.1f).SetUpdate(true);
    }
    protected override void DoStateTransition(SelectionState state, bool instant)
    {
        base.DoStateTransition(state, instant);

#if UNITY_EDITOR
        if (!Application.isPlaying) return;
#endif

        if (instant) return;

        switch (state)
        {
            case SelectionState.Selected:
                if (UIHighlighter.UsingNavigation) SetBlueprint();
                break;
        }
    }
}
