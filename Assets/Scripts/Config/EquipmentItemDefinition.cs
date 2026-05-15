using System;
using System.Collections.Generic;
using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/EquipmentItemDefinition", fileName = "ItemDef_", order = -999)]
	public class EquipmentItemDefinition : ItemDefinition
	{
		[field: Header("Equipment")]
		[field: SerializeField] public EquipmentSlotType EquipmentSlot { get; private set; }

		[field: Header("Stats")]
		[field: SerializeField] public List<EquipmentStat> EquipmentStats { get; private set; } = new List<EquipmentStat>();
	}
	
	[Serializable]
	public class EquipmentStat
	{
		[field: SerializeField] public PlayerStat PlayerStat { get; private set; }
		[field: SerializeField, Min(0)] public float Value { get; private set; }
	}
}