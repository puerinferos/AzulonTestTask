using System;
using Config;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class EquipmentSlotView : MonoBehaviour
{
	[Header("Slot")]
	[SerializeField] private EquipmentSlot slot;

	[Header("UI")]
	[SerializeField] private Button button;
	[SerializeField] private TMP_Text slotNameText;
	[SerializeField] private Image equippedItemIcon;
	[SerializeField] private Image emptySlotIcon;
	[SerializeField] private GameObject selectedFrame;

	public EquipmentSlot Slot => slot;

	public event Action<EquipmentSlotView> Clicked;

	private void Awake()
	{
		button.onClick.AddListener(OnClicked);

		if (slot != null)
			slot.Changed += OnSlotChanged;

		Refresh();
	}

	private void OnDestroy()
	{
		button.onClick.RemoveListener(OnClicked);

		if (slot != null)
			slot.Changed -= OnSlotChanged;
	}

	public void Refresh()
	{
		if (slot == null)
			return;

		slotNameText.text = slot.DisplayName;

		if (slot.HasItem)
		{
			equippedItemIcon.enabled = true;
			equippedItemIcon.sprite = slot.CurrentItem.Definition.Icon;

			if (emptySlotIcon != null)
				emptySlotIcon.enabled = false;
		}
		else
		{
			equippedItemIcon.enabled = false;
			equippedItemIcon.sprite = null;

			if (emptySlotIcon != null)
				emptySlotIcon.enabled = true;
		}
	}

	public void SetSelected(bool selected)
	{
		if (selectedFrame != null)
			selectedFrame.SetActive(selected);
	}

	private void OnSlotChanged(EquipmentSlot changedSlot)
	{
		Refresh();
	}

	private void OnClicked()
	{
		Clicked?.Invoke(this);
	}
}
