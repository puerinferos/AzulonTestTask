using System;
using Runtime;
using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/EquipmentSlot", fileName = "EquipmentSlot", order = -999)]
	public class EquipmentSlot : ScriptableObject
	{
		[field: SerializeField] public string DisplayName { get; private set; }
		[field: SerializeField] public EquipmentSlotType Type { get; private set; }
		[field: SerializeField] public bool Enabled { get; private set; }
		public bool HasItem => CurrentItem != null;
		public Item CurrentItem { get; private set; }
		public event Action<EquipmentSlot> Changed;
		
		public bool CanEquip(Item item)
		{
			if (!Enabled)
				return false;

			if (item == null)
				return false;

			if (item.Definition is not EquipmentItemDefinition equipmentDefinition)
				return false;

			return equipmentDefinition.EquipmentSlot == Type;
		}

		public bool TryToEquipItem(Item item)
		{
			if (!CanEquip(item))
				return false;
			
			CurrentItem = item;
			
			Changed?.Invoke(this);
			return true;
		}

		public void Clear()
		{
			CurrentItem = null;
			Changed?.Invoke(this);
		}
	}
}
