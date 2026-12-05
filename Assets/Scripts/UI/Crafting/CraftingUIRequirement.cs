using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CraftingUIRequirement : MonoBehaviour
{
    public bool Unknown
    {
        get => _unknown;
        set
        {
            _unknown = value;

            icon.gameObject.SetActive(!value);
            questionMarkIcon.SetActive(value);
        }
    }
    private bool _unknown;

    [SerializeField] private Color defaultColor = Color.white;
    [SerializeField] private Color defaultBackgroundColor = Color.white;

    [Space]
    [SerializeField] private Color inactiveColor = Color.white;
    [SerializeField] private Color inactiveBackgroundColor = Color.white;
    /*
    [Space]
    [SerializeField] private Color unknownColor = Color.white;
    [SerializeField] private Color unknownBackgroundColor = Color.white;
    */

    [Space]
    [SerializeField] private Image icon;
    [SerializeField] private GameObject questionMarkIcon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text countText;
    private string _countTextFormat = null;

    [Space]
    [SerializeField] private GameObject check;
    [SerializeField] private GameObject x;

    [Space]
    [SerializeField] private Graphic[] colorGraphics;
    [SerializeField] private Graphic[] backgroundColorGraphics;

    public string Name
    {
        get => nameText == null ? null : nameText.text;
        set
        {
            if (nameText != null)
            {
                nameText.text = value;
            }
        }
    }
    public int RequiredAmount { get; set; }
    public ResourceType Type { get; set; }
    public Item Item { get; set; }
    public Sprite Icon { get => icon.sprite; set => icon.sprite = value; }

    private void SetColor(Color color, Color backgroundColor)
    {
        foreach (var graphic in colorGraphics)
        {
            graphic.color = color;
        }

        foreach (var graphic in backgroundColorGraphics)
        {
            graphic.color = backgroundColor;
        }
    }

    public void UpdateRequirement()
    {
        if (_countTextFormat == null) _countTextFormat = countText.text;

        if (Unknown)
        {
            countText.text = "???";
            //SetColor(unknownColor, unknownBackgroundColor);
            SetColor(EnumStyle.DisabledColor, EnumStyle.DisabledBackgroundColor);
            check.SetActive(false);
            return;
        }

        Inventory inv = Inventory.Instance;

        int count = Item != null ? inv.GetItemAmount(Item) : inv.GetResource(Type);
        bool hasEnough = count >= RequiredAmount;

        if (Item != null && RequiredAmount == 1)
        {
            countText.text = hasEnough ? "Crafted" : "Not Crafted";
        }
        else
        {
            countText.text = string.Format(_countTextFormat, count, RequiredAmount);
        }

        check.SetActive(hasEnough);
        //x.SetActive(!hasEnough);

        if (!hasEnough)
        {
            SetColor(inactiveColor, inactiveBackgroundColor);
        }
        else if (Item != null)
        {
            if (Item.Color.a > 0 && Item.BackgroundColor.a > 0)
            {
                SetColor(Item.Color, Item.BackgroundColor);
            }
            else
            {
                SetColor(defaultColor, defaultBackgroundColor);
            }
        }
        else
        {
            SetColor(EnumStyle.GetResourceColor(Type), EnumStyle.GetResourceBackgroundColor(Type));
        }
    }
}
