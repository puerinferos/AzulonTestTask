using System;
using Config;
using Runtime;

public sealed class EquipmentService
{
	private readonly InventoryService inventoryService;
	private readonly EquipmentModel equipmentModel;

	public EquipmentModel EquipmentModel => equipmentModel;

	public event Action EquipmentChanged;
	public event Action<EquipmentSlot, Item> ItemEquipped;
	public event Action<EquipmentSlot> ItemUnequipped;

	public EquipmentService(
		InventoryModel<Item> inventoryModel,
		EquipmentModel equipmentModel)
		: this(new InventoryService(inventoryModel), equipmentModel)
	{
	}

	public EquipmentService(
		InventoryService inventoryService,
		EquipmentModel equipmentModel)
	{
		this.inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
		this.equipmentModel = equipmentModel ?? throw new ArgumentNullException(nameof(equipmentModel));
	}

	public bool CanEquip(Item item)
	{
		if (item == null)
			return false;

		if (item.Definition is not EquipmentItemDefinition equipmentDefinition)
			return false;
		
		if (!inventoryService.Model.Contains((x)=>x == item))
			return false;

		EquipmentSlotType equippable = equipmentDefinition.EquipmentSlot;

		return equippable != null;
	}
	
	public bool TryEquip(Item item, EquipmentSlot slot)
	{
		if (!CanEquip(item))
			return false;
		
		if (item.Definition is not EquipmentItemDefinition equipmentDefinition)
			return false;

		EquipmentSlot targetSlot = slot ?? equipmentModel.GetSlotForItem(item);

		if (targetSlot == null || !targetSlot.CanEquip(item))
			return false;

		Item previouslyEquippedItem = targetSlot.CurrentItem;

		if (!inventoryService.TryRemoveItemStack(item))
			return false;

		if (previouslyEquippedItem != null && !inventoryService.TryAddItemStack(previouslyEquippedItem))
		{
			inventoryService.TryAddItemStack(item);
			return false;
		}

		equipmentModel.SetEquippedItem(item, targetSlot);

		ItemEquipped?.Invoke(targetSlot, item);
		EquipmentChanged?.Invoke();

		return true;
	}

	public bool TryUnequip(EquipmentSlot slot)
	{
		if (slot == null)
			return false;

		if (!equipmentModel.TryGetEquippedItem(slot, out Item item))
			return false;

		if (!inventoryService.TryAddItemStack(item))
			return false;

		equipmentModel.ClearSlot(slot);

		ItemUnequipped?.Invoke(slot);
		EquipmentChanged?.Invoke();

		return true;
	}

	public bool IsEquipped(Item item)
	{
		return equipmentModel.IsEquipped(item);
	}
}
