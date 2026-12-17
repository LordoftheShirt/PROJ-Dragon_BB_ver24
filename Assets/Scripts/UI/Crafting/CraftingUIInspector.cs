using DG.Tweening;
using FMOD.Studio;
using FMODUnity;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUIInspector : MonoBehaviour
{
    public Action OnCraft { get; set; }

    public Button CraftButton => craftButton;

    [SerializeField] private GameObject noBlueprintView;
    [SerializeField] private GameObject normalView;

    [Space]
    [SerializeField] private Image icon;
    [SerializeField] private GameObject questionMarkIcon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    //[SerializeField] private TMP_Text requirementsText;
    [SerializeField] private TMP_Text amountText;
    private string _amountTextFormat;

    [Space]
    [SerializeField] private CraftingUIRequirement requirementTemplate;
    [SerializeField] private Button craftButton;
    [SerializeField] private Image craftButtonImage;
    private bool _canCraft;
    [SerializeField] private TMP_Text craftButtonText;

    [Header("Bookmark")]
    [SerializeField] private Button bookmarkButton;
    [SerializeField] private GameObject[] disableAfterFirstBookmarkPress;
    [SerializeField] private Image bookmarkButtonBg;
    [SerializeField] private Image bookmarkIcon;
    [SerializeField] private Sprite bookmarkFilledSprite;
    private Sprite _bookmarkSprite;
    [SerializeField] private TMP_Text bookmarkButtonText;
    [SerializeField] private Color bookmarkHighlightedColor = Color.white;
    private Color _bookmarkNormalColor;

    [Header("SFX")]
    [SerializeField] private EventReference craftSfx;
    [SerializeField] private EventReference errorSfx;
    private EventInstance _craftSfxInstance;

    private bool _clickedBookmarkButton;

    private List<CraftingUIRequirement> _requirements = new();
    private Blueprint _currentBlueprint;
    private CraftingUIBlueprint.UIState _state;

    private void Awake()
    {
        _amountTextFormat = amountText.text;
        requirementTemplate.gameObject.SetActive(false);

        _bookmarkNormalColor = bookmarkButtonBg.color;
        _bookmarkSprite = bookmarkIcon.sprite;
    }

    public void SelectBlueprint(CraftingUIBlueprint blueprintUI, bool forced = false)
    {
        Blueprint blueprint = blueprintUI == null ? null : blueprintUI.Blueprint;
        if (!forced && blueprint == _currentBlueprint) return;

        foreach (var requirement in _requirements)
        {
            Destroy(requirement.gameObject);
        }
        _requirements.Clear();

        _currentBlueprint = blueprint;

        if (blueprint == null)
        {
            noBlueprintView.SetActive(true);
            normalView.SetActive(false);
            return;
        }

        _state = blueprintUI.State;
        bool unknown = _state == CraftingUIBlueprint.UIState.Unknown;

        noBlueprintView.SetActive(false);
        normalView.SetActive(true);
        
        Item item = blueprint.Result;

        if (unknown)
        {
            icon.gameObject.SetActive(false);
            questionMarkIcon.SetActive(true);

            nameText.text = "Unknown blueprint";
            descriptionText.text = "Explore the wilderness to recover this blueprint";
        }
        else
        {
            icon.gameObject.SetActive(true);
            questionMarkIcon.SetActive(false);

            icon.sprite = item == null ? null : item.Icon;
            nameText.text = item == null ? blueprint.name : item.Name;
            descriptionText.text = item == null ? "<MISSING DESCRIPTION>" : item.Description;
        }

        CraftingUIRequirement CreateRequirement()
        {
            var requirement = Instantiate(requirementTemplate, requirementTemplate.transform.parent);
            requirement.gameObject.SetActive(true);

            _requirements.Add(requirement);

            return requirement;
        }

        if (blueprint.ItemRequirements != null)
        {
            foreach (var itemRequirement in blueprint.ItemRequirements)
            {
                var requirement = CreateRequirement();

                requirement.Unknown = unknown;
                requirement.RequiredAmount = 1;
                if (unknown)
                {
                    requirement.Name = "???";
                }
                else
                {
                    requirement.Name = itemRequirement.Name;
                    requirement.Item = itemRequirement;
                    requirement.Icon = itemRequirement.Icon;
                }
            }
        }

        foreach (var pair in blueprint.Ingredients)
        {
            var requirement = CreateRequirement();

            ResourceType type = pair.Type;
            requirement.Unknown = unknown;

            if (unknown)
            {
                requirement.Name = "???";
            }
            else
            {
                requirement.Name = type.GetDisplayString(pair.Amount != 1);
                requirement.Type = type;
                requirement.Icon = EnumStyle.GetResourceIcon(type);
                requirement.RequiredAmount = pair.Amount;
            }
        }

        UpdateInteractable();
    }

    public void Craft()
    {
        if (!_canCraft)
        {
            RuntimeManager.PlayOneShot(errorSfx);
            return;
        }

        if (_currentBlueprint == null || !craftButton.interactable) return;

        //Debug.Log("CRAFT!");

        Inventory inv = Inventory.Instance;

        foreach (var pair in _currentBlueprint.Ingredients)
        {
            inv.RemoveResource(pair.Type, pair.Amount);
        }

        inv.AddItem(_currentBlueprint.Result, _currentBlueprint.ResultAmount);

        BlueprintTracker.RemoveBlueprint(_currentBlueprint);
        UpdateBookmarkButton(false);

        UpdateInteractable();

        if (_craftSfxInstance.isValid())
        {
            _craftSfxInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            _craftSfxInstance.release();
            _craftSfxInstance.clearHandle();
        }
        _craftSfxInstance = RuntimeManager.CreateInstance(craftSfx);
        _craftSfxInstance.start();

        if (UIHighlighter.UsingNavigation) craftButton.Select();

        OnCraft?.Invoke();
    }

    private void UpdateInteractable()
    {
        if (_currentBlueprint == null) return;

        Inventory inv = Inventory.Instance;

        // THIS IS A PLACEHOLDER WAY TO DISPLAY THE REQUIREMENTS FOR NOW
        /*
        string text = "Requirements:\n";

        foreach (var pair in _currentBlueprint.Ingredients)
        {
            int amount = inv.GetResource(pair.Type);
            text += $"{pair.Type.GetDisplayString()} <color={(amount >= pair.Amount ? "green" : "red")}>{amount}/{pair.Amount}</color>\n";
        }

        if (_currentBlueprint.ItemRequirements != null)
        {
            foreach (var item in _currentBlueprint.ItemRequirements)
            {
                bool hasItem = inv.HasItem(item);
                text += $"{item.Name} <color={(hasItem ? "green>1/1" : "red>0/1")}</color>\n";
            }
        }

        requirementsText.text = text;
        */

        foreach (var requirement in _requirements)
        {
            requirement.UpdateRequirement();
        }

        Item result = _currentBlueprint.Result;

        if (result == null || result.UnlimitedStackSize)
        {
            amountText.gameObject.SetActive(false);
        }
        else
        {
            amountText.gameObject.SetActive(true);
            amountText.text = string.Format(_amountTextFormat, inv.GetItemAmount(result), result.MaxStackSize);
        }
        
        // Set craft button
        if (_state == CraftingUIBlueprint.UIState.Unknown)
        {
            _canCraft = false;
            craftButtonText.text = "Blueprint missing";
            craftButtonImage.color = Color.red;
        }
        else
        {
            bool hasItem = Inventory.Instance.HasItem(result);
            bool atMaxStack = _currentBlueprint.AtMaxStack();
            bool isConsumable = _currentBlueprint.Result != null && _currentBlueprint.Result.Consumable;
            bool fufillsIngredientRequirements = _currentBlueprint.FufillsIngredientRequirements();
            bool fufillsItemRequirements = _currentBlueprint.FufillsItemRequirements();
            bool canCraft = !atMaxStack && fufillsIngredientRequirements && fufillsItemRequirements;

            _canCraft = canCraft;
            craftButtonImage.color = canCraft ? Color.white : Color.red;

            if (!isConsumable && hasItem)
            {
                craftButtonText.text = "Already crafted!";
                craftButtonImage.color = Color.green;
            }
            else if (canCraft)
            {
                craftButtonText.text = "Craft!";
            }
            else if (isConsumable && atMaxStack)
            {
                craftButtonText.text = "Capacity reached";
            }
            else if (!fufillsItemRequirements)
            {
                craftButtonText.text = "Prerequisite required";
            }
            else if (!fufillsIngredientRequirements)
            {
                craftButtonText.text = "Insufficient resources";
            }
            else
            {
                craftButtonText.text = "Cannot craft";
            }
        }

        UpdateBookmarkButton(BlueprintTracker.IsTracking(_currentBlueprint));
    }

    public void Bookmark()
    {
        if (_currentBlueprint == null || !Inventory.Instance.HasBlueprint(_currentBlueprint)) return;

        _clickedBookmarkButton = true;

        bool bookmarked = BlueprintTracker.IsTracking(_currentBlueprint);

        if (bookmarked)
        {
            BlueprintTracker.RemoveBlueprint(_currentBlueprint);
        }
        else
        {
            BlueprintTracker.AddBlueprint(_currentBlueprint);
        }

        // Inverted
        UpdateBookmarkButton(!bookmarked);
    }

    private void UpdateBookmarkButton(bool bookmarked)
    {
        if (!_clickedBookmarkButton)
        {
            bool enable = _currentBlueprint != null && _state == CraftingUIBlueprint.UIState.Normal;
            foreach (var o in disableAfterFirstBookmarkPress)
            {
                o.SetActive(enable);
            }
        }
        else
        {
            foreach (var o in disableAfterFirstBookmarkPress)
            {
                o.SetActive(false);
            }
        }

        bookmarkButtonBg.DOKill();
        bookmarkButtonBg.DOColor(bookmarked ? bookmarkHighlightedColor : _bookmarkNormalColor, 0.1f).SetUpdate(true);

        bookmarkIcon.sprite = bookmarked ? bookmarkFilledSprite : _bookmarkSprite;
        bookmarkButtonText.text = bookmarked ? "Untrack Blueprint" : "Track Blueprint";
    }
}
