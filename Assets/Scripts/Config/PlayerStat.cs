using UnityEngine;

namespace Config
{
	[CreateAssetMenu(menuName = "Inventory/Types/PlayerStat", fileName = "PlayerStat", order = -1000)]
	public class PlayerStat : ScriptableObject
	{
		[field: SerializeField] public string DisplayName { get; private set; }
		[field: SerializeField] public float InitialValue { get; private set; }
	}
}
