using System;
using System.Collections.Generic;
using Config;
using UnityEngine;

public sealed class EquipmentView : MonoBehaviour
{
	[SerializeField] private List<EquipmentSlotView> slotViews = new();

	public event Action<EquipmentSlot> SlotClicked;

	private void Awake()
	{
		foreach (EquipmentSlotView slotView in slotViews)
		{
			if (slotView == null)
				continue;

			slotView.Clicked += OnSlotViewClicked;
		}

		Refresh();
	}

	private void OnDestroy()
	{
		foreach (EquipmentSlotView slotView in slotViews)
		{
			if (slotView == null)
				continue;

			slotView.Clicked -= OnSlotViewClicked;
		}
	}

	public void Refresh()
	{
		foreach (EquipmentSlotView slotView in slotViews)
		{
			if (slotView == null)
				continue;

			slotView.Refresh();
		}
	}

	public void SetSelectedSlot(EquipmentSlot selectedSlot)
	{
		foreach (EquipmentSlotView slotView in slotViews)
		{
			if (slotView == null)
				continue;

			slotView.SetSelected(slotView.Slot == selectedSlot);
		}
	}

	private void OnSlotViewClicked(EquipmentSlotView slotView)
	{
		if (slotView.Slot == null)
			return;

		SlotClicked?.Invoke(slotView.Slot);
	}
}
