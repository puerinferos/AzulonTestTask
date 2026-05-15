using System;
using System.Collections.Generic;
using Config;
using Runtime;

public sealed class CatalogService
{
    private readonly InventoryItemDatabase itemDatabase;
    private readonly InventoryModel<Item> inventoryModel;
    private readonly List<Item> availableItems = new();

    public event Action CatalogChanged;

    public CatalogService(
        InventoryItemDatabase itemDatabase,
        InventoryModel<Item> inventoryModel)
    {
        this.itemDatabase = itemDatabase ?? throw new ArgumentNullException(nameof(itemDatabase));
        this.inventoryModel = inventoryModel ?? throw new ArgumentNullException(nameof(inventoryModel));

        BuildAvailableItems();
    }

    public IReadOnlyList<Item> GetAllAvailableItems()
    {
        return availableItems;
    }

    public bool CanTakeItem(Item item)
    {
        if (item == null || item.Definition == null)
            return false;

        return HasSpaceFor(item.Definition, item.Quantity);
    }

    public bool TryTakeItem(Item item)
    {
        if (!CanTakeItem(item))
            return false;

        AddItem(item.Definition, item.Quantity);
        CatalogChanged?.Invoke();

        return true;
    }

    private void BuildAvailableItems()
    {
        availableItems.Clear();

        foreach (ItemDefinition definition in itemDatabase.Items)
        {
            if (definition == null)
                continue;

            availableItems.Add(new Item(definition, 1));
        }
    }

    private bool HasSpaceFor(
        ItemDefinition definition,
        int amount)
    {
        int remaining = amount;

        foreach (Item item in inventoryModel.Items)
        {
            if (remaining <= 0)
                break;

            if (!item.CanStackWith(definition))
                continue;

            remaining -= Math.Min(item.GetFreeStackSpace(), remaining);
        }

        if (remaining <= 0)
            return true;

        int maxStack = Math.Max(1, definition.MaxStack);
        int requiredSlots = (int)Math.Ceiling(remaining / (float)maxStack);

        return inventoryModel.FreeSlots >= requiredSlots;
    }

    private void AddItem(
        ItemDefinition definition,
        int amount)
    {
        int remaining = amount;

        foreach (Item item in inventoryModel.Items)
        {
            if (remaining <= 0)
                break;

            if (!item.CanStackWith(definition))
                continue;

            int addAmount = Math.Min(item.GetFreeStackSpace(), remaining);
            item.AddQuantity(addAmount);
            remaining -= addAmount;
        }

        while (remaining > 0)
        {
            int stackAmount = Math.Min(Math.Max(1, definition.MaxStack), remaining);
            inventoryModel.AddItem(new Item(definition, stackAmount));
            remaining -= stackAmount;
        }
    }
}
