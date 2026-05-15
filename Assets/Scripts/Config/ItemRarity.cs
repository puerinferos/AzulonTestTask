using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/Types/ItemRarity", fileName = "ItemRarity", order = -1000)]
	public class ItemRarity : ScriptableObject
	{
		[field: SerializeField] public string DisplayName { get; private set; }
		[field: SerializeField] public Sprite BackgroundSprite { get; private set; }
		[field: SerializeField] public float SellMultiplier { get; private set; }
	}
}