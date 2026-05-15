using System;
using Config;

namespace Runtime
{
	public class Item
	{
		public string InstanceId { get; }
		public ItemDefinition Definition { get; }
		public int Quantity { get; private set; }

		public Item(ItemDefinition definition, int quantity)
		{
			if (definition == null)
				throw new ArgumentNullException(nameof(definition));

			if (quantity <= 0)
				throw new ArgumentOutOfRangeException(nameof(quantity));

			InstanceId = Guid.NewGuid().ToString();
			Definition = definition;
			Quantity = quantity;
		}

		public bool CanStackWith(ItemDefinition definition)
		{
			return Definition == definition
			       && Definition.MaxStack > 1
			       && Quantity < Definition.MaxStack;
		}

		public int GetFreeStackSpace()
		{
			return Definition.MaxStack - Quantity;
		}

		public void AddQuantity(int amount)
		{
			if (amount <= 0)
				throw new ArgumentOutOfRangeException(nameof(amount));

			Quantity += amount;
		}

		public void RemoveQuantity(int amount)
		{
			if (amount <= 0)
				throw new ArgumentOutOfRangeException(nameof(amount));

			Quantity -= amount;

			if (Quantity < 0)
				Quantity = 0;
		}
	}
}