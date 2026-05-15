using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/Types/ItemType", fileName = "ItemType", order = -1000)]
	public class ItemType : ScriptableObject
	{
		[field: SerializeField] public string DisplayName { get; private set; }
	}
}