using Config;
using UnityEngine;

public sealed class LootService
{
	public bool TryRollLoot(
		LootTableDefinition lootTable,
		out ItemDefinition item)
	{
		item = null;

		if (lootTable == null || lootTable.TotalWeight <= 0)
			return false;

		int roll = Random.Range(0, lootTable.TotalWeight);
		int currentWeight = 0;

		foreach (LootEntry entry in lootTable.Entries)
		{
			if (entry == null || entry.Item == null)
				continue;

			currentWeight += entry.Weight;

			if (roll < currentWeight)
			{
				item = entry.Item;
				return true;
			}
		}

		return false;
	}
}