using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/ItemDefinition", fileName = "ItemDefinition", order = -999)]
	public class ItemDefinition : ScriptableObject
	{
		[field: SerializeField] public string Id { get; protected set; }
		[field: SerializeField] public string DisplayName { get; protected set; }
		[field: SerializeField] public string Description { get; protected set; }
		[field: SerializeField] public Sprite Icon { get; protected set; }
		[field: SerializeField] public int MaxStack { get; protected set; }

		[field: SerializeField] public ItemType Type { get; protected set; }
		[field: SerializeField] public ItemRarity[] AvailableRarities { get; protected set; }
	}
}