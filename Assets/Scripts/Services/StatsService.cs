using System;
using Config;
using Runtime;
using UnityEngine;

public sealed class StatsService
{
    private readonly EquipmentSlot[] equipmentSlots;
    private readonly PlayerStat clickDamageStat;
    private readonly PlayerStat clickDamageMultiplierStat;
    private readonly PlayerStat clickCritRateStat;
    private readonly PlayerStat clickCritDamageStat;
    private readonly int fallbackClickDamage;

    public StatsService(
        EquipmentSlot[] equipmentSlots,
        int baseClickDamage)
        : this(equipmentSlots, null, null, null, null, baseClickDamage)
    {
    }

    public StatsService(
        EquipmentSlot[] equipmentSlots,
        PlayerStat clickDamageStat,
        PlayerStat clickDamageMultiplierStat,
        PlayerStat clickCritRateStat,
        PlayerStat clickCritDamageStat)
        : this(
            equipmentSlots,
            clickDamageStat,
            clickDamageMultiplierStat,
            clickCritRateStat,
            clickCritDamageStat,
            1)
    {
    }

    private StatsService(
        EquipmentSlot[] equipmentSlots,
        PlayerStat clickDamageStat,
        PlayerStat clickDamageMultiplierStat,
        PlayerStat clickCritRateStat,
        PlayerStat clickCritDamageStat,
        int fallbackClickDamage)
    {
        this.equipmentSlots = equipmentSlots ?? Array.Empty<EquipmentSlot>();
        this.clickDamageStat = clickDamageStat;
        this.clickDamageMultiplierStat = clickDamageMultiplierStat;
        this.clickCritRateStat = clickCritRateStat;
        this.clickCritDamageStat = clickCritDamageStat;
        this.fallbackClickDamage = Mathf.Max(1, fallbackClickDamage);
    }

    public int CalculateDamage()
    {
        float damage = clickDamageStat != null
            ? CalculateStatValue(clickDamageStat)
            : fallbackClickDamage;

        float multiplier = clickDamageMultiplierStat != null
            ? CalculateStatValue(clickDamageMultiplierStat)
            : 1f;

        float critRate = clickCritRateStat != null
            ? Mathf.Clamp01(CalculateStatValue(clickCritRateStat))
            : 0f;

        float critDamage = clickCritDamageStat != null
            ? CalculateStatValue(clickCritDamageStat)
            : 1f;

        float averageDamage = damage * multiplier * Mathf.Lerp(1f, critDamage, critRate);

        return Mathf.Max(1, Mathf.RoundToInt(averageDamage));
    }

    public float CalculateStatValue(PlayerStat stat)
    {
        if (stat == null)
            return 0f;

        return CalculateTotalStatValue(stat, stat.InitialValue);
    }

    private float CalculateTotalStatValue(
        PlayerStat targetStat,
        float baseValue)
    {
        float value = baseValue;

        foreach (EquipmentSlot slot in equipmentSlots)
        {
            if (slot == null || !slot.HasItem)
                continue;

            value += CalculateItemStatValue(slot.CurrentItem, targetStat);
        }

        return value;
    }

    private float CalculateItemStatValue(
        Item item,
        PlayerStat targetStat)
    {
        if (item?.Definition is not EquipmentItemDefinition equipmentDefinition)
            return 0f;

        if (equipmentDefinition.EquipmentStats == null)
            return 0f;

        float value = 0f;

        foreach (EquipmentStat stat in equipmentDefinition.EquipmentStats)
        {
            if (stat == null)
                continue;

            if (stat.PlayerStat == null)
                continue;

            if (targetStat != null && stat.PlayerStat != targetStat)
                continue;

            value += stat.Value;
        }

        return value;
    }
}
