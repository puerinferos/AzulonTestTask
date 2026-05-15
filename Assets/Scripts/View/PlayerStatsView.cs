using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class PlayerStatsView : MonoBehaviour
{
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private PlayerStat[] stats;

    private StatsService statsService;
    private EquipmentService equipmentService;

    public void Construct(
        StatsService statsService,
        EquipmentService equipmentService)
    {
        this.statsService = statsService;
        this.equipmentService = equipmentService;

        if (this.equipmentService != null)
            this.equipmentService.EquipmentChanged += OnEquipmentChanged;

        Refresh();
    }

    private void OnDestroy()
    {
        if (equipmentService != null)
            equipmentService.EquipmentChanged -= OnEquipmentChanged;
    }

    public void Refresh()
    {
        EnsureText();

        if (statsText == null || statsService == null)
            return;

        if (stats == null || stats.Length == 0)
        {
            statsText.text = string.Empty;
            return;
        }

        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        foreach (PlayerStat stat in stats)
        {
            if (stat == null)
                continue;

            if (builder.Length > 0)
                builder.AppendLine();

            builder.Append(GetStatName(stat));
            builder.Append(": ");
            builder.Append(statsService.CalculateStatValue(stat).ToString("0.##"));
        }

        statsText.text = builder.ToString();
    }

    private void OnEquipmentChanged()
    {
        Refresh();
    }

    private string GetStatName(PlayerStat stat)
    {
        return string.IsNullOrWhiteSpace(stat.DisplayName)
            ? stat.name
            : stat.DisplayName;
    }

    private void EnsureText()
    {
        if (statsText != null)
            return;

        GameObject textObject = new GameObject("PlayerStatsText");
        textObject.transform.SetParent(transform, false);

        RectTransform rectTransform = textObject.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0f, 0f);
        rectTransform.anchorMax = new Vector2(1f, 1f);
        rectTransform.offsetMin = new Vector2(16f, 12f);
        rectTransform.offsetMax = new Vector2(-16f, -12f);

        LayoutElement layoutElement = textObject.AddComponent<LayoutElement>();
        layoutElement.ignoreLayout = true;

        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        text.raycastTarget = false;
        text.fontSize = 22f;
        text.alignment = TextAlignmentOptions.BottomLeft;
        text.color = Color.white;

        statsText = text;
    }
}
