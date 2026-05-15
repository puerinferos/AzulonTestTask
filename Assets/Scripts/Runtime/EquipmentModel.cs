using System;
using System.Collections.Generic;
using System.Linq;
using Config;

namespace Runtime
{
	public class EquipmentModel
	{
		private readonly List<EquipmentSlot> equippedItems = new();

		public IReadOnlyList<EquipmentSlot> EquippedItems => equippedItems;
		
		public event Action<EquipmentSlot, Item> ItemEquipped;
		public event Action<EquipmentSlot, Item> ItemUnequipped;

		public EquipmentModel()
		{
		}

		public EquipmentModel(IEnumerable<EquipmentSlot> slots)
		{
			if (slots == null)
				return;

			foreach (EquipmentSlot slot in slots)
			{
				if (slot != null && !equippedItems.Contains(slot))
					equippedItems.Add(slot);
			}
		}

		public bool TryGetEquippedItem(
			EquipmentSlot slot,
			out Item item)
		{
			item = null;

			if (slot == null)
				return false;
			
			if (slot.HasItem)
			{
				item = slot.CurrentItem;
				return true;
			}

			return false;
		}

		public void SetEquippedItem(Item item, EquipmentSlot slot)
		{
			if(item.Definition is not EquipmentItemDefinition definition)
				return;
			
			if (slot == null)
				return;

			if (slot.HasItem)
				ItemUnequipped?.Invoke(slot, slot.CurrentItem);
			
			slot.TryToEquipItem(item);
		}
		
		public void SetEquippedItem(Item item)
		{
			if(item.Definition is not EquipmentItemDefinition definition)
				return;
			
			EquipmentSlot slot = GetSlotForItem(item);

			if (slot != null)
				SetEquippedItem(item, slot);
		}

		public EquipmentSlot GetSlotForItem(Item item)
		{
			if (item?.Definition is not EquipmentItemDefinition definition)
				return null;

			return equippedItems.FirstOrDefault(x => x.Type == definition.EquipmentSlot);
		}

		public void ClearSlot(EquipmentSlot slot)
		{
			if (slot != null)
				slot.Clear();
		}

		public bool IsEquipped(Item item)
		{
			if (item == null)
				return false;

			foreach (EquipmentSlot slot in equippedItems)
			{
				if (slot.HasItem && slot.CurrentItem == item)
					return true;
			}

			return false;
		}
	}
}
