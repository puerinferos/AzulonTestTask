using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/Types/EquipmentSlotType", fileName = "EquipmentSlotType", order = -999)]
	public class EquipmentSlotType : ScriptableObject
	{
		[field: SerializeField] public string DisplayName { get; private set; }
	}
}