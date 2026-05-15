using UnityEngine;

namespace Config
{
    [CreateAssetMenu(menuName = "Game/Enemy Definition", fileName = "EnemyDefinition_", order = 1000)]
    public sealed class EnemyDefinition : ScriptableObject
    {
        [field: SerializeField] public string DisplayName { get; private set; }
        [field: SerializeField, Min(1)] public int BaseHealth { get; private set; } = 10;
        [field: SerializeField] public Sprite Icon { get; private set; }
        [field: SerializeField] public LootTableDefinition LootTable { get; private set; }
    }
}
