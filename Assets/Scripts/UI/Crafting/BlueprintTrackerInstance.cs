using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BlueprintTrackerInstance : MonoBehaviour
{
    private Blueprint _blueprint;

    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private Color craftableStatusTextColor = Color.green;
    [SerializeField] private Color uncraftableStatusTextColor = Color.red;

    [Space]
    [SerializeField] private CraftingUIRequirement craftingRequirementTemplate;
    private List<CraftingUIRequirement> _craftingRequirements = new();

    private void OnEnable()
    {
        Inventory.OnResourceChanged += OnResourceChanged;
    }

    private void OnDisable()
    {
        Inventory.OnResourceChanged -= OnResourceChanged;
    }

    private void OnResourceChanged(ResourceType type, int count, int change)
    {
        foreach (var requirement in _craftingRequirements)
        {
            if (requirement.Type == type)
            {
                requirement.UpdateRequirement();
            }
        }

        UpdateStatus();
    }

    private void Awake()
    {
        craftingRequirementTemplate.gameObject.SetActive(false);
    }

    public void Setup(Blueprint blueprint)
    {
        _blueprint = blueprint;
        Item item = blueprint.Result;

        if (item != null)
        {
            icon.sprite = item.Icon;
            nameText.text = item.Name;
        }

        foreach (var ingredient in blueprint.Ingredients)
        {
            var requirement = Instantiate(craftingRequirementTemplate, craftingRequirementTemplate.transform.parent);
            requirement.gameObject.SetActive(true);

            _craftingRequirements.Add(requirement);

            requirement.Type = ingredient.Type;
            requirement.Icon = ingredient.Type.GetIcon();
            requirement.RequiredAmount = ingredient.Amount;
            requirement.UpdateRequirement();
        }

        UpdateStatus();
    }

    private void UpdateStatus()
    {
        Inventory inv = Inventory.Instance;
        List<string> ingredients = new();

        bool hasAllIngredients = true;

        foreach (var ingredient in _blueprint.Ingredients)
        {
            int count = inv.GetResource(ingredient.Type);

            // Doesn't fufill this ingredient requirement
            if (count < ingredient.Amount)
            {
                hasAllIngredients = false;
                int needed = ingredient.Amount - count;
                ingredients.Add(needed + " " + ingredient.Type.GetDisplayString(needed != 1));
            }
        }

        if (hasAllIngredients)
        {
            statusText.text = "Ready to craft!";
            statusText.color = craftableStatusTextColor;
        }
        else
        {
            string result = "Missing ";

            int length = ingredients.Count;
            for (int i = 0; i < length; i++)
            {
                result += ingredients[i];

                if (i == length - 2)
                {
                    result += " & ";
                }
                else if (i < length - 1)
                {
                    result += ", ";
                }
            }

            statusText.text = result;
            statusText.color = uncraftableStatusTextColor;
        }
    }
}
