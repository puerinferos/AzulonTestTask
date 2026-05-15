using System;
using Config;
using Runtime;

public sealed class InventoryService
{
    private readonly InventoryModel<Item> model;

    public InventoryModel<Item> Model => model;

    public event Action InventoryChanged;
    public event Action<Item> ItemChanged;
    public event Action<Item> ItemAdded;
    public event Action<Item> ItemRemoved;

    public InventoryService(InventoryModel<Item> model)
    {
        this.model = model;
    }

    public bool TryAddItem(
        ItemDefinition definition,
        int amount = 1)
    {
        if (definition == null)
            return false;

        if (amount <= 0)
            return false;

        int remainingAfterStacking = CalculateRemainingAfterStacking(definition, amount);
        int requiredNewStacks = CalculateRequiredNewStacks(definition, remainingAfterStacking);

        if (model.FreeSlots < requiredNewStacks)
            return false;

        AddItem(definition, amount);
        InventoryChanged?.Invoke();

        return true;
    }

    public bool TryAddItemStack(Item item)
    {
        if (item == null)
            return false;

        if (model.Contains(x => x == item))
            return false;

        if (model.FreeSlots <= 0)
            return false;

        model.AddItem(item);
        ItemAdded?.Invoke(item);
        InventoryChanged?.Invoke();

        return true;
    }

    public bool TryRemoveItemStack(Item item)
    {
        if (item == null)
            return false;

        if (!model.Contains(x => x == item))
            return false;

        model.RemoveItem(item);
        ItemRemoved?.Invoke(item);
        InventoryChanged?.Invoke();

        return true;
    }

    public bool TryRemoveItem(Item item, int amount = 1)
    {
        if (item == null)
            return false;

        if (!model.Contains((x)=>x == item))
            return false;

        if (amount <= 0)
            return false;

        if (item.Quantity < amount)
            return false;

        item.RemoveQuantity(amount);

        if (item.Quantity <= 0)
        {
            model.RemoveItem(item);
            ItemRemoved?.Invoke(item);
        }
        else
        {
            ItemChanged?.Invoke(item);
        }

        InventoryChanged?.Invoke();
        return true;
    }

    private int CalculateRemainingAfterStacking(
        ItemDefinition definition,
        int amount)
    {
        int remaining = amount;

        foreach (Item item in model.Items)
        {
            if (remaining <= 0)
                break;

            if (!item.CanStackWith(definition))
                continue;

            int addAmount = Math.Min(item.GetFreeStackSpace(), remaining);
            remaining -= addAmount;
        }

        return remaining;
    }

    private int CalculateRequiredNewStacks(
        ItemDefinition definition,
        int remainingAmount)
    {
        if (remainingAmount <= 0)
            return 0;

        int maxStack = Math.Max(1, definition.MaxStack);
        return (int)Math.Ceiling(remainingAmount / (float)maxStack);
    }

    private void AddItem(
        ItemDefinition definition,
        int amount)
    {
        int remaining = amount;

        foreach (Item item in model.Items)
        {
            if (remaining <= 0)
                break;

            if (!item.CanStackWith(definition))
                continue;

            int addAmount = Math.Min(item.GetFreeStackSpace(), remaining);
            item.AddQuantity(addAmount);
            remaining -= addAmount;

            ItemChanged?.Invoke(item);
        }

        while (remaining > 0)
        {
            int stackAmount = Math.Min(definition.MaxStack, remaining);

            Item newItem = new Item(definition, stackAmount);
            model.AddItem(newItem);

            remaining -= stackAmount;

            ItemAdded?.Invoke(newItem);
        }
    }
}
