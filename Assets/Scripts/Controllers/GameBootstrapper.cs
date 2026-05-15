using Config;
using Runtime;
using UnityEngine;

public sealed class GameBootstrapper : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private int inventoryCapacity = 30;
    [SerializeField] private EquipmentSlot[] equipmentSlots;
    [SerializeField] private PlayerStat clickDamageStat;
    [SerializeField] private PlayerStat clickDamageMultiplierStat;
    [SerializeField] private PlayerStat clickCritRateStat;
    [SerializeField] private PlayerStat clickCritDamageStat;
    [SerializeField] private EnemyDefinition[] enemyDefinitions;
    [SerializeField] private InventoryItemDatabase itemDatabase;

    [Header("Starting Items")]
    [SerializeField] private StartingInventoryItem[] startingItems;

    [Header("Controllers")]
    [SerializeField] private InventoryScreenController inventoryScreenController;
    [SerializeField] private CombatScreenController combatScreenController;
    [SerializeField] private CatalogScreenController catalogScreenController;
    [SerializeField] private PlayerStatsView playerStatsView;

    private InventoryModel<Item> inventoryModel;
    private EquipmentModel equipmentModel;
    private InventoryService inventoryService;
    private EquipmentService equipmentService;
    private StatsService statsService;
    private LootService lootService;
    private CombatService combatService;
    private CatalogService catalogService;

    private void Awake()
    {
        CreateModels();
        CreateServices();
        AddStartingItems();
        ConstructControllers();
    }

    private void CreateModels()
    {
        inventoryModel = new InventoryModel<Item>(inventoryCapacity);
        equipmentModel = new EquipmentModel(equipmentSlots);
    }

    private void CreateServices()
    {
        inventoryService = new InventoryService(inventoryModel);

        equipmentService = new EquipmentService(
            inventoryService,
            equipmentModel);

        statsService = new StatsService(
            equipmentSlots,
            clickDamageStat,
            clickDamageMultiplierStat,
            clickCritRateStat,
            clickCritDamageStat);

        lootService = new LootService();

        combatService = new CombatService(
            enemyDefinitions,
            statsService,
            lootService,
            inventoryService);

        catalogService = new CatalogService(
            itemDatabase,
            inventoryModel);
    }

    private void AddStartingItems()
    {
        if (startingItems == null)
            return;

        foreach (StartingInventoryItem startingItem in startingItems)
        {
            if (startingItem == null || startingItem.ItemDefinition == null)
                continue;

            inventoryService.TryAddItem(
                startingItem.ItemDefinition,
                startingItem.Quantity);
        }
    }

    private void ConstructControllers()
    {
        if (inventoryScreenController != null)
        {
            inventoryScreenController.Construct(
                inventoryService,
                equipmentService);
        }

        if (combatScreenController != null)
            combatScreenController.Construct(combatService);

        if (catalogScreenController != null)
            catalogScreenController.Construct(catalogService);

        if (playerStatsView != null)
            playerStatsView.Construct(statsService, equipmentService);
    }
}
