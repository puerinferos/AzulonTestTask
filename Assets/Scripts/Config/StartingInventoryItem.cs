using System;
using UnityEngine;

namespace Config
{
    [Serializable]
    public sealed class StartingInventoryItem
    {
        [field: SerializeField] public ItemDefinition ItemDefinition { get; private set; }
        [field: SerializeField, Min(1)] public int Quantity { get; private set; } = 1;
    }
}
