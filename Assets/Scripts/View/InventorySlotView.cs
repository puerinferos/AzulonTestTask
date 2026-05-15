using System;
using Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class InventorySlotView : MonoBehaviour
{
	[SerializeField] private Button button;
	[SerializeField] private Image iconImage;
	[SerializeField] private TMP_Text quantityText;

	private Item item;
	private int index;

	public Item Item => item;
	public int Index => index;

	public event Action<InventorySlotView> Clicked;

	private void Awake()
	{
		button.onClick.AddListener(HandleClick);
	}

	private void OnDestroy()
	{
		button.onClick.RemoveListener(HandleClick);
	}

	public void Bind(int newIndex, Item newItem)
	{
		index = newIndex;
		item = newItem;

		bool hasItem = item != null;

		iconImage.enabled = hasItem;

		if (!hasItem)
		{
			iconImage.sprite = null;
			quantityText.text = string.Empty;
			return;
		}

		iconImage.sprite = item.Definition.Icon;
		quantityText.text = item.Quantity > 1 ? item.Quantity.ToString() : string.Empty;
	}

	private void HandleClick()
	{
		Clicked?.Invoke(this);
	}
}