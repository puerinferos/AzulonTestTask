using System;
using UnityEngine;
using UnityEngine.UI;

public sealed class CatalogScreenController : MonoBehaviour
{
	[SerializeField] private CatalogView catalogView;
    [SerializeField] private Button openCatalogButton;
    [SerializeField] private Button closeCatalogButton;

	private CatalogService catalogService;

	public void Construct(CatalogService catalogService)
	{
		this.catalogService = catalogService ?? throw new ArgumentNullException(nameof(catalogService));

		if (catalogView != null)
			catalogView.Hide();
		
		openCatalogButton.onClick.AddListener(OpenCatalog);
		closeCatalogButton.onClick.AddListener(CloseCatalog);
	}

	private void OpenCatalog()
	{
		if (catalogView == null)
			return;

		openCatalogButton.gameObject.SetActive(false);
		catalogView.Show(
			catalogService.GetAllAvailableItems(),
			catalogService);
	}

	public void CloseCatalog()
	{
		openCatalogButton.gameObject.SetActive(true);
		if (catalogView != null)
			catalogView.Hide();
	}
}
