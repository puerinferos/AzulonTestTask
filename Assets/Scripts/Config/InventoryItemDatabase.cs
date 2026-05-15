using System.Collections.Generic;
using Config;
using UnityEngine;

[CreateAssetMenu(
    menuName = "Inventory/Item Database",
    fileName = "InventoryItemDatabase",
    order = 1000)]
public sealed class InventoryItemDatabase : ScriptableObject
{
    [SerializeField] private List<ItemDefinition> items = new();

    public IReadOnlyList<ItemDefinition> Items => items;

    public bool TryGetItemById(string id, out ItemDefinition item)
    {
        foreach (ItemDefinition candidate in items)
        {
            if (candidate == null)
                continue;

            if (candidate.Id == id)
            {
                item = candidate;
                return true;
            }
        }

        item = null;
        return false;
    }

    public List<ItemDefinition> GetItemsByType(ItemType type)
    {
        List<ItemDefinition> result = new();

        foreach (ItemDefinition item in items)
        {
            if (item == null)
                continue;

            if (item.Type == type)
                result.Add(item);
        }

        return result;
    }

    public List<EquipmentItemDefinition> GetEquipmentItems()
    {
        List<EquipmentItemDefinition> result = new();

        foreach (ItemDefinition item in items)
        {
            if (item is EquipmentItemDefinition equipmentItem)
                result.Add(equipmentItem);
        }

        return result;
    }

    public List<EquipmentItemDefinition> GetEquipmentItemsBySlot(EquipmentSlotType slotType)
    {
        List<EquipmentItemDefinition> result = new();

        if (slotType == null)
            return result;

        foreach (ItemDefinition item in items)
        {
            if (item is not EquipmentItemDefinition equipmentItem)
                continue;

            if (equipmentItem.EquipmentSlot == slotType)
                result.Add(equipmentItem);
        }

        return result;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        ValidateDuplicateIds();
        ValidateNullItems();
    }

    private void ValidateNullItems()
    {
        foreach (ItemDefinition item in items)
        {
            if (item == null)
            {
                Debug.LogWarning(
                    $"{nameof(InventoryItemDatabase)} contains null item reference.",
                    this);
            }
        }
    }

    private void ValidateDuplicateIds()
    {
        HashSet<string> usedIds = new();

        foreach (ItemDefinition item in items)
        {
            if (item == null)
                continue;

            if (string.IsNullOrWhiteSpace(item.Id))
            {
                Debug.LogWarning(
                    $"Item '{item.name}' has empty Id.",
                    item);
                continue;
            }

            if (!usedIds.Add(item.Id))
            {
                Debug.LogWarning(
                    $"Duplicate item Id found: '{item.Id}'.",
                    this);
            }
        }
    }
#endif
}
