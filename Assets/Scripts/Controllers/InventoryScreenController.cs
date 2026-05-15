using System;
using Config;
using Runtime;
using UnityEngine;

public sealed class InventoryScreenController : MonoBehaviour
{
    [Header("Views")]
    [SerializeField] private InventoryView inventoryView;
    [SerializeField] private EquipmentView equipmentView;
    [SerializeField] private ItemDetailsView itemDetailsView;

    private InventoryService inventoryService;
    private EquipmentService equipmentService;

    private Item selectedItem;
    private EquipmentSlot selectedEquipmentSlot;

    public void Construct(
        InventoryService inventoryService,
        EquipmentService equipmentService)
    {
        this.inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        this.equipmentService = equipmentService ?? throw new ArgumentNullException(nameof(equipmentService));

        Subscribe();
        RefreshAll();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        inventoryView.ItemClicked += OnItemClicked;
        equipmentView.SlotClicked += OnEquipmentSlotClicked;

        if (itemDetailsView != null)
        {
            itemDetailsView.EquipClicked += OnEquipClicked;
            itemDetailsView.UnequipClicked += OnUnequipClicked;
            itemDetailsView.CloseClicked += OnDetailsCloseClicked;
        }

        inventoryService.InventoryChanged += OnInventoryChanged;
        equipmentService.EquipmentChanged += OnEquipmentChanged;
    }

    private void Unsubscribe()
    {
        if (inventoryView != null)
            inventoryView.ItemClicked -= OnItemClicked;

        if (equipmentView != null)
            equipmentView.SlotClicked -= OnEquipmentSlotClicked;

        if (itemDetailsView != null)
        {
            itemDetailsView.EquipClicked -= OnEquipClicked;
            itemDetailsView.UnequipClicked -= OnUnequipClicked;
            itemDetailsView.CloseClicked -= OnDetailsCloseClicked;
        }

        if (inventoryService != null)
            inventoryService.InventoryChanged -= OnInventoryChanged;

        if (equipmentService != null)
            equipmentService.EquipmentChanged -= OnEquipmentChanged;
    }

    private void OnItemClicked(Item item)
    {
        selectedItem = item;
        selectedEquipmentSlot = null;

        RefreshAll();
    }

    private void OnEquipmentSlotClicked(EquipmentSlot slot)
    {
        selectedEquipmentSlot = slot;

        if (slot != null && slot.HasItem)
        {
            selectedItem = slot.CurrentItem;
        }
        else
        {
            selectedItem = null;
        }

        RefreshAll();
    }

    private void OnEquipClicked()
    {
        if (selectedItem == null)
            return;

        bool result = equipmentService.TryEquip(selectedItem, selectedEquipmentSlot);

        if (!result)
            return;

        ClearSelection();
        RefreshAll();
    }

    private void OnUnequipClicked()
    {
        if (selectedEquipmentSlot == null)
            return;

        bool result = equipmentService.TryUnequip(selectedEquipmentSlot);

        if (!result)
            return;

        ClearSelection();
        RefreshAll();
    }

    private void OnDetailsCloseClicked()
    {
        ClearSelection();
        RefreshAll();
    }

    private void OnInventoryChanged()
    {
        if (selectedItem != null && !inventoryService.Model.Contains(x=> x == selectedItem))
        {
            selectedItem = null;
            selectedEquipmentSlot = null;
        }

        RefreshAll();
    }

    private void OnEquipmentChanged()
    {
        RefreshAll();
    }

    private void RefreshAll()
    {
        RefreshInventory();
        RefreshEquipment();
        RefreshItemDetails();
    }

    private void RefreshInventory()
    {
        inventoryView.Refresh(
            inventoryService.Model.Items,
            inventoryService.Model.Capacity,
            selectedItem);
    }

    private void RefreshEquipment()
    {
        equipmentView.Refresh();
        equipmentView.SetSelectedSlot(selectedEquipmentSlot);
    }

    private void RefreshItemDetails()
    {
        if (selectedItem == null)
        {
            if (itemDetailsView != null)
                itemDetailsView.Hide();
            return;
        }

        if (itemDetailsView == null)
            return;

        bool canEquip = equipmentService.CanEquip(selectedItem);
        bool canUnequip = selectedEquipmentSlot != null
                          && selectedEquipmentSlot.CurrentItem == selectedItem;
        bool canSell = false;

        itemDetailsView.Show(
            selectedItem,
            canEquip,
            canSell,
            canUnequip);
    }

    private void ClearSelection()
    {
        selectedItem = null;
        selectedEquipmentSlot = null;
    }
}
