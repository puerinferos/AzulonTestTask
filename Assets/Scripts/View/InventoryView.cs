using UnityEngine;
using System;
using System.Collections.Generic;
using Runtime;
using TMPro;
using UnityEngine.UI;

public sealed class InventoryView : MonoBehaviour
{
	[Header("Cells")]
    [SerializeField] private InventorySlotView cellPrefab;
    [SerializeField] private Transform cellsRoot;
    [SerializeField] private int visibleCellCount = 30;

    [Header("Pagination")]
    [SerializeField] private Button previousPageButton;
    [SerializeField] private Button nextPageButton;
    [SerializeField] private TMP_Text pageText;

    private readonly List<InventorySlotView> cells = new();

    private IReadOnlyList<Item> currentItems;
    private Item selectedItem;
    private int capacity;
    private int currentPage;

    public event Action<Item> ItemClicked;

    private void Awake()
    {
        previousPageButton.onClick.AddListener(PreviousPage);
        nextPageButton.onClick.AddListener(NextPage);

        BuildCells();
    }

    private void OnDestroy()
    {
        previousPageButton.onClick.RemoveListener(PreviousPage);
        nextPageButton.onClick.RemoveListener(NextPage);

        foreach (InventorySlotView cell in cells)
        {
            if (cell != null)
                cell.Clicked -= HandleCellClicked;
        }
    }

    public void Refresh(
        IReadOnlyList<Item> items,
        int inventoryCapacity,
        Item selected)
    {
        currentItems = items;
        capacity = inventoryCapacity;
        selectedItem = selected;

        int maxPage = GetMaxPage();
        currentPage = Mathf.Clamp(currentPage, 0, maxPage);

        RefreshCells();
        RefreshPagination();
    }

    private void BuildCells()
    {
        for (int i = 0; i < visibleCellCount; i++)
        {
            InventorySlotView cell = Instantiate(cellPrefab, cellsRoot);
            cell.Clicked += HandleCellClicked;
            cells.Add(cell);
        }
    }

    private void RefreshCells()
    {
        int startIndex = currentPage * visibleCellCount;

        for (int i = 0; i < cells.Count; i++)
        {
            int globalIndex = startIndex + i;
            Item item = GetItemAt(globalIndex);
            bool selected = item != null && item == selectedItem;

            cells[i].Bind(globalIndex, item);
        }
    }

    private Item GetItemAt(int index)
    {
        if (currentItems == null)
            return null;

        if (index < 0 || index >= currentItems.Count)
            return null;

        return currentItems[index];
    }

    private void HandleCellClicked(InventorySlotView cell)
    {
        if (cell.Item == null)
            return;

        ItemClicked?.Invoke(cell.Item);
    }

    private void PreviousPage()
    {
        if (currentPage <= 0)
            return;

        currentPage--;
        RefreshCells();
        RefreshPagination();
    }

    private void NextPage()
    {
        if (currentPage >= GetMaxPage())
            return;

        currentPage++;
        RefreshCells();
        RefreshPagination();
    }

    private int GetMaxPage()
    {
        if (capacity <= 0)
            return 0;

        return Mathf.Max(0, Mathf.CeilToInt(capacity / (float)visibleCellCount) - 1);
    }

    private void RefreshPagination()
    {
        int maxPage = GetMaxPage();

        previousPageButton.interactable = currentPage > 0;
        nextPageButton.interactable = currentPage < maxPage;

        pageText.text = $"{currentPage + 1} / {maxPage + 1}";
    }
}