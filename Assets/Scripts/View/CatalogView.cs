using System;
using System.Collections.Generic;
using Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CatalogView : MonoBehaviour
{
    [Header("Root")]
    [SerializeField] private GameObject root;

    [Header("Cells")]
    [SerializeField] private InventorySlotView cellPrefab;
    [SerializeField] private Transform cellsRoot;
    [SerializeField] private int visibleCellCount = 30;

    [Header("Pagination")]
    [SerializeField] private Button previousPageButton;
    [SerializeField] private Button nextPageButton;
    [SerializeField] private TMP_Text pageText;

    private readonly List<InventorySlotView> cells = new();

    private IReadOnlyList<Item> currentItems = Array.Empty<Item>();
    private CatalogService catalogService;
    private int currentPage;

    private void Awake()
    {
        previousPageButton.onClick.AddListener(PreviousPage);
        nextPageButton.onClick.AddListener(NextPage);

        BuildCells();
        Hide();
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

    public void Show(
        IReadOnlyList<Item> items,
        CatalogService service)
    {
        currentItems = items ?? Array.Empty<Item>();
        catalogService = service ?? throw new ArgumentNullException(nameof(service));
        currentPage = Mathf.Clamp(currentPage, 0, GetMaxPage());

        root.SetActive(true);
        RefreshCells();
        RefreshPagination();
    }

    public void Hide()
    {
        if (root != null)
            root.SetActive(false);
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
            cells[i].Bind(globalIndex, GetItemAt(globalIndex));
        }
    }

    private Item GetItemAt(int index)
    {
        if (index < 0 || index >= currentItems.Count)
            return null;

        return currentItems[index];
    }

    private void HandleCellClicked(InventorySlotView cell)
    {
        if (cell.Item == null || catalogService == null)
            return;

        catalogService.TryTakeItem(cell.Item);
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
        if (currentItems.Count <= 0 || visibleCellCount <= 0)
            return 0;

        return Mathf.Max(0, Mathf.CeilToInt(currentItems.Count / (float)visibleCellCount) - 1);
    }

    private void RefreshPagination()
    {
        int maxPage = GetMaxPage();

        previousPageButton.interactable = currentPage > 0;
        nextPageButton.interactable = currentPage < maxPage;
        pageText.text = $"{currentPage + 1} / {maxPage + 1}";
    }
}
