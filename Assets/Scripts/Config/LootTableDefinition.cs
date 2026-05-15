using System;
using System.Collections.Generic;
using Config;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loot/Loot Table", fileName = "LootTable_")]
public sealed class LootTableDefinition : ScriptableObject
{
	[SerializeField] private List<LootEntry> entries = new();

	public IReadOnlyList<LootEntry> Entries => entries;

	public int TotalWeight
	{
		get
		{
			int result = 0;

			foreach (LootEntry entry in entries)
			{
				if (entry == null || entry.Item == null)
					continue;

				result += entry.Weight;
			}

			return result;
		}
	}
}

[Serializable]
public sealed class LootEntry
{
	[SerializeField] private ItemDefinition item;
	[Min(1)]
	[SerializeField] private int weight = 1;

	public ItemDefinition Item => item;
	public int Weight => weight;
}