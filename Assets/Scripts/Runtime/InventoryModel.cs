using System;
using System.Collections.Generic;
using System.Linq;

namespace Runtime
{
	/*public class InventoryModel
	{
		private readonly List<Item> items = new();

		public int Capacity { get; }
		public IReadOnlyList<Item> Items => items;

		public int UsedSlots => items.Count;
		public int FreeSlots => Capacity - UsedSlots;
		public bool IsFull => FreeSlots <= 0;

		public InventoryModel(int capacity)
		{
			Capacity = capacity;
		}

		public bool Contains(Item item)
		{
			return item != null && items.Contains(item);
		}

		public bool ContainsDefinition(ItemDefinition definition)
		{
			foreach (Item item in items)
			{
				if (item.Definition == definition)
					return true;
			}

			return false;
		}

		public void AddItemStack(Item item)
		{
			items.Add(item);
		}

		public void RemoveItemStack(Item item)
		{
			items.Remove(item);
		}
	}*/

	public class InventoryModel<T>
	{
		private IComparer<T> _activeSorter;
		public List<T> Items { get; protected set; } = new();
		public int Capacity { get; protected set; }
		public int FreeSlots => HasLimitedCapacity ? Capacity - Items.Count : int.MaxValue;
		public bool HasLimitedCapacity => Capacity > 0;

		public InventoryModel(int capacity = 0)
		{
			LimitCapacity(capacity);
		}
		
		public void LimitCapacity(int capacity) => 
			Capacity = capacity;
		
		public void AddItem(T item) 
		{
			if(HasLimitedCapacity && Items.Count >= Capacity)
				return;
			
			Items.Add(item);	
		}
		
		public void ApplySort(IComparer<T> sorter)
		{
			_activeSorter = sorter;
			
			if (_activeSorter != null) 
				Items.Sort(_activeSorter);
		}

		public bool Contains(Func<T, bool> predicate) => 
			Items.Any(predicate);

		public void RemoveItem(T item) => 
			Items.Remove(item);
	}
}