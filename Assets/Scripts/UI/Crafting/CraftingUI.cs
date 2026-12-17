using DG.Tweening;
using FMODUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CraftingUI : Singleton<CraftingUI>
{
    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            _isOpen = value;

            if (_isOpen)
            {
                Open();
            }
            else
            {
                Close();
            }
        }
    }
    private bool _isOpen;

    public HashSet<string> OpenedDropdowns { get; } = new();

    public CraftingUIInspector Inspector => inspector;

    private static readonly BlueprintComparer _blueprintComparer = new();

    [SerializeField] private List<Blueprint> blacklist;
    [SerializeField] private GameObject mainPanel;
    
    [Space]
    [SerializeField] private Selectable closeButton;
    [SerializeField] private BlueprintCategory startingCategory;
    [SerializeField] private CraftingUICategory categoryTemplate;
    private CraftingUICategory[] _categories;
    [SerializeField] private RectTransform blueprintParent;
    [SerializeField] private CraftingUIDropdown dropdownTemplate;
    private Dictionary<BlueprintCategory, Dictionary<string, CraftingUIDropdown>> _dropdownUIMap = new();
    [SerializeField] private CraftingUIBlueprint blueprintTemplate;
    private Dictionary<BlueprintCategory, List<CraftingUIBlueprint>> _blueprintUIMap = new();

    [Space]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private CraftingUIInspector inspector;

    [Space]
    [SerializeField] private ResourceUISlot resourceSlotTemplate;

    [Space]
    [SerializeField] private List<string> startOpenDropdowns = new();

    [Space]
    [SerializeField] private InputActionReference closeInput;
    [SerializeField] private EventReference openSfx;
    [SerializeField] private EventReference closeSfx;

    private BlueprintCategory[] _allCategories;
    private BlueprintCategory _currentCategory;
    private int _categoryAmount;

    public CraftingUIBlueprint SelectedCraftingUIBlueprint
    {
        get => _selectedCraftingUIBlueprint;
        set
        {
            if (_selectedCraftingUIBlueprint != null) _selectedCraftingUIBlueprint.SetSelectedVisuals(false);

            _selectedCraftingUIBlueprint = value;

            if (_selectedCraftingUIBlueprint != null)
            {
                _selectedCraftingUIBlueprint.SetSelectedVisuals(true);

                inspector.SelectBlueprint(value);
                inspector.CraftButton.SetNavigationLeft(value);
            }
        }
    }
    private CraftingUIBlueprint _selectedCraftingUIBlueprint;

    private void Start()
    {
        // Create categories
        _allCategories = (BlueprintCategory[])Enum.GetValues(typeof(BlueprintCategory));
        _categoryAmount = _allCategories.Length;
        _categories = new CraftingUICategory[_categoryAmount];
        _currentCategory = startingCategory;

        for (int i = 0; i < _categoryAmount; i++)
        {
            BlueprintCategory category = _allCategories[i];

            CraftingUICategory newCategory = Instantiate(categoryTemplate, categoryTemplate.transform.parent);
            newCategory.Category = category;

            _categories[i] = newCategory;
        }

        // Navigation for categories
        for (int i = 1; i < _categoryAmount; i++)
        {
            _categories[i].SetNavigationLeft(_categories[i - 1], true);
        }

        closeButton.SetNavigationLeft(_categories[_categoryAmount - 1], true);

        // Create resource slots
        ResourceType[] resourceTypes = ResourceTypeUtil.GetAllResourceTypes();
        foreach (ResourceType resourceType in resourceTypes)
        {
            ResourceUISlot slot = Instantiate(resourceSlotTemplate, resourceSlotTemplate.transform.parent);
            slot.Type = resourceType;

            slot.gameObject.SetActive(true);
        }

        // Hide templates
        categoryTemplate.gameObject.SetActive(false);
        dropdownTemplate.gameObject.SetActive(false);
        blueprintTemplate.gameObject.SetActive(false);
        resourceSlotTemplate.gameObject.SetActive(false);

        mainPanel.SetActive(false);

        closeInput.action.performed += OnCloseInput;

        foreach (var dropdown in startOpenDropdowns)
        {
            OpenedDropdowns.Add(dropdown);
        }

        // Create blueprints (& dropdowns)
        List<Blueprint> blueprints = new(AssetStorage.GetAssetsOfType<Blueprint>());
        blueprints.Sort(_blueprintComparer);

        foreach (Blueprint blueprint in blueprints)
        {
            if (blueprint == null) continue;
            if (blacklist.Contains(blueprint)) continue;

            BlueprintCategory category = blueprint.Category;
            string subCategory = blueprint.SubCategory;

            CraftingUIBlueprint newBlueprint = Instantiate(blueprintTemplate, blueprintParent);
            newBlueprint.Blueprint = blueprint;
            newBlueprint.SetSelectedVisuals(false, true);
            newBlueprint.SetNavigationRight(inspector.CraftButton);

            // Place in a sub category (dropdown)
            if (!string.IsNullOrEmpty(subCategory))
            {
                if (!_dropdownUIMap.ContainsKey(category))
                {
                    _dropdownUIMap[category] = new();
                }

                if (!_dropdownUIMap[category].TryGetValue(subCategory, out CraftingUIDropdown dropdown))
                {
                    dropdown = Instantiate(dropdownTemplate, blueprintParent);
                    dropdown.Name = subCategory;
                    _dropdownUIMap[category][subCategory] = dropdown;
                }

                dropdown.AddToContent(newBlueprint.transform);
            }

            if (!_blueprintUIMap.ContainsKey(category))
            {
                _blueprintUIMap[category] = new();
            }

            _blueprintUIMap[category].Add(newBlueprint);
        }
    }

    private void OnDestroy()
    {
        closeInput.action.performed -= OnCloseInput;
    }

    public void ChangeCategory(BlueprintCategory category, bool forced = false)
    {
        //Debug.Log($"Changing to category: {category.GetDisplayString()}");

        if (_currentCategory == category && !forced) return;

        StartCoroutine(ResetScrollVerticalPos());

        inspector.SelectBlueprint(null);

        _currentCategory = category;
        int index = category.GetIndex();

        for (int i = 0; i < _categoryAmount; i++)
        {
            _categories[i].SetState(i == index);
        }

        foreach (var pair in _dropdownUIMap)
        {
            bool enable = pair.Key == category;

            foreach (var pair2 in pair.Value)
            {
                pair2.Value.gameObject.SetActive(enable);
            }
        }

        foreach (var pair in _blueprintUIMap)
        {
            bool enable = pair.Key == category;

            foreach (var blueprint in pair.Value)
            {
                blueprint.SetSelectedVisuals(false, true);
                blueprint.gameObject.SetActive(enable);

                blueprint.UpdateState();
                blueprint.UpdateStateVisuals();
            }
        }

        UpdateCurrentCategoryNavigation();
    }

    private IEnumerator ResetScrollVerticalPos()
    {
        void Reset()
        {
            scrollRect.DOKill();
            scrollRect.velocity = Vector2.zero;
            scrollRect.verticalNormalizedPosition = 1;
        }

        Reset();

        yield return new WaitForEndOfFrame();

        Reset();
    }

    public void UpdateCurrentCategoryNavigation()
    {
        CraftingUICategory currentCraftingUICategory = _categories[_currentCategory.GetIndex()];

        int childCount = blueprintParent.childCount;
        Selectable oldSelectable = null;
        bool isFirst = true;
        void SetSelectable(Selectable selectable)
        {
            if (isFirst)
            {
                selectable.SetNavigationUp(currentCraftingUICategory, true);
                isFirst = false;
            }
            else
            {
                selectable.SetNavigationUp(oldSelectable, true);
            }

            oldSelectable = selectable;
        }

        foreach (Transform child in blueprintParent)
        {
            if (!child.gameObject.activeSelf) continue;

            CraftingUIDropdown dropdown = child.GetComponent<CraftingUIDropdown>();

            Selectable selectable = dropdown != null ? dropdown.Selectable : child.GetComponent<CraftingUIBlueprint>();

            if (selectable == null) continue;

            SetSelectable(selectable);

            if (dropdown != null && dropdown.IsOpen)
            {
                foreach (Transform dropdownChild in dropdown.Content)
                {
                    if (!dropdownChild.gameObject.activeSelf) continue;
                    CraftingUIBlueprint blueprint = dropdownChild.GetComponent<CraftingUIBlueprint>();
                    if (blueprint == null) continue;
                    SetSelectable(blueprint);
                }
            }
        }

        if (oldSelectable != null) oldSelectable.SetNavigationDown(null);
    }

    public void Open()
    {
        if (_isOpen) return;
        _isOpen = true;

        RuntimeManager.PlayOneShot(openSfx);

        EventSystem.current.SetSelectedGameObject(closeButton.gameObject);

        Time.timeScale = 0;

        mainPanel.SetActive(true);

        scrollRect.verticalNormalizedPosition = 0;

        /*
        foreach (var pair in _dropdownUIMap)
        {
            foreach (var pair2 in pair.Value)
            {
                Destroy(pair2.Value.gameObject);
            }
        }

        foreach (var pair in _blueprintUIMap)
        {
            foreach (var craftingBlueprint in pair.Value)
            {
                Destroy(craftingBlueprint.gameObject);
            }
        }

        _dropdownUIMap.Clear();
        _blueprintUIMap.Clear();

        // Create blueprints (& dropdowns)
        List<Blueprint> blueprints = AssetStorage.GetAssetsOfType<Blueprint>().ToList();

        blueprints.Sort(_blueprintComparer);

        foreach (Blueprint blueprint in blueprints)
        {
            if (blueprint == null) continue;

            BlueprintCategory category = blueprint.Category;
            string subCategory = blueprint.SubCategory;

            CraftingUIBlueprint newBlueprint = Instantiate(blueprintTemplate, blueprintParent);
            newBlueprint.Blueprint = blueprint;
            newBlueprint.SetSelectedVisuals(false, true);
            newBlueprint.SetNavigationRight(inspector.CraftButton);

            // Place in a sub category (dropdown)
            if (!string.IsNullOrEmpty(subCategory))
            {
                if (!_dropdownUIMap.ContainsKey(category))
                {
                    _dropdownUIMap[category] = new();
                }

                if (!_dropdownUIMap[category].TryGetValue(subCategory, out CraftingUIDropdown dropdown))
                {
                    dropdown = Instantiate(dropdownTemplate, blueprintParent);
                    dropdown.Name = subCategory;
                    _dropdownUIMap[category][subCategory] = dropdown;
                }

                dropdown.AddToContent(newBlueprint.transform);
            }

            if (!_blueprintUIMap.ContainsKey(category))
            {
                _blueprintUIMap[category] = new();
            }

            _blueprintUIMap[category].Add(newBlueprint);
        }
        */

        inspector.SelectBlueprint(null, true);
        ChangeCategory(_currentCategory, true);

        // Open dropdowns
        foreach (BlueprintCategory category in _allCategories)
        {
            if (!_dropdownUIMap.TryGetValue(category, out var dict)) continue;

            foreach (string name in OpenedDropdowns)
            {
                if (!dict.TryGetValue(name, out var dropdown)) continue;

                dropdown.Set(true, true);
            }
        }
    }

    public void Close()
    {
        if (!_isOpen) return;
        _isOpen = false;

        RuntimeManager.PlayOneShot(closeSfx);

        Time.timeScale = 1;

        InputMapManager.Instance.EnablePlayerMap();
        mainPanel.SetActive(false);
    }

    private void OnCloseInput(InputAction.CallbackContext ctx)
    {
        Close();
    }
}
