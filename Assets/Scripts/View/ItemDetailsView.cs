using System;
using System.Text;
using Config;
using Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ItemDetailsView : MonoBehaviour
{
    [Header("Root")]
    [SerializeField] private GameObject root;

    [Header("Item Info")]
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text rarityText;
    [SerializeField] private TMP_Text typeText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text statsText;

    [Header("Buttons")]
    [SerializeField] private Button equipButton;
    [SerializeField] private Button unequipButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private Button closeButton;

    public event Action EquipClicked;
    public event Action UnequipClicked;
    public event Action SellClicked;
    public event Action CloseClicked;

    private void Awake()
    {
        if (equipButton != null)
            equipButton.onClick.AddListener(OnEquipButtonClicked);

        if (unequipButton != null)
            unequipButton.onClick.AddListener(OnUnequipButtonClicked);

        if (sellButton != null)
            sellButton.onClick.AddListener(OnSellButtonClicked);

        if (closeButton != null)
            closeButton.onClick.AddListener(OnCloseButtonClicked);

        Hide();
    }

    private void OnDestroy()
    {
        if (equipButton != null)
            equipButton.onClick.RemoveListener(OnEquipButtonClicked);

        if (unequipButton != null)
            unequipButton.onClick.RemoveListener(OnUnequipButtonClicked);

        if (sellButton != null)
            sellButton.onClick.RemoveListener(OnSellButtonClicked);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(OnCloseButtonClicked);
    }

    public void Show(
        Item item,
        bool canEquip,
        bool canSell,
        bool canUnequip = false)
    {
        if (item == null)
        {
            Hide();
            return;
        }

        root.SetActive(true);

        ItemDefinition definition = item.Definition;

        iconImage.enabled = definition.Icon != null;
        iconImage.sprite = definition.Icon;

        nameText.text = definition.DisplayName;
        rarityText.text = BuildRarityText(definition);
        typeText.text = definition.Type != null
            ? definition.Type.DisplayName
            : "No Type";

        descriptionText.text = definition.Description;
        statsText.text = BuildStatsText(item);

        if (equipButton != null)
        {
            equipButton.gameObject.SetActive(!canUnequip);
            equipButton.interactable = canEquip;
        }

        if (unequipButton != null)
        {
            unequipButton.gameObject.SetActive(canUnequip);
            unequipButton.interactable = canUnequip;
        }

        if (sellButton != null)
            sellButton.interactable = canSell;
    }

    public void Hide()
    {
        root.SetActive(false);
    }

    private string BuildStatsText(Item item)
    {
        if (item.Definition is EquipmentItemDefinition equipment)
        {
            return BuildEquipmentStatsText(equipment);
        }

        return $"Stack: {item.Quantity}/{item.Definition.MaxStack}";
    }

    private string BuildRarityText(ItemDefinition definition)
    {
        if (definition.AvailableRarities == null || definition.AvailableRarities.Length == 0)
            return "No Rarity";

        StringBuilder builder = new StringBuilder();

        for (int i = 0; i < definition.AvailableRarities.Length; i++)
        {
            ItemRarity rarity = definition.AvailableRarities[i];

            if (rarity == null)
                continue;

            if (builder.Length > 0)
                builder.Append(", ");

            builder.Append(rarity.DisplayName);
        }

        return builder.Length > 0 ? builder.ToString() : "No Rarity";
    }

    private string BuildEquipmentStatsText(EquipmentItemDefinition equipment)
    {
        StringBuilder builder = new StringBuilder();

        builder.Append("Slot: ");
        builder.AppendLine(equipment.EquipmentSlot != null
            ? equipment.EquipmentSlot.DisplayName
            : "No Slot");

        if (equipment.EquipmentStats == null || equipment.EquipmentStats.Count == 0)
        {
            builder.Append("No Stats");
            return builder.ToString();
        }

        foreach (EquipmentStat stat in equipment.EquipmentStats)
        {
            if (stat == null || stat.PlayerStat == null)
                continue;

            builder.Append("+");
            builder.Append(stat.Value.ToString("0.#"));
            builder.Append(" ");
            builder.AppendLine(GetStatName(stat.PlayerStat));
        }

        return builder.ToString().TrimEnd();
    }

    private string GetStatName(PlayerStat stat)
    {
        if (stat == null)
            return string.Empty;

        return string.IsNullOrWhiteSpace(stat.DisplayName)
            ? stat.name
            : stat.DisplayName;
    }

    private void OnEquipButtonClicked()
    {
        EquipClicked?.Invoke();
    }

    private void OnUnequipButtonClicked()
    {
        UnequipClicked?.Invoke();
    }

    private void OnSellButtonClicked()
    {
        SellClicked?.Invoke();
    }

    private void OnCloseButtonClicked()
    {
        CloseClicked?.Invoke();
    }
}
