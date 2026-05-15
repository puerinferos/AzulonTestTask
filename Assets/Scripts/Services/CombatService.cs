using System;
using Config;
using Runtime;
using UnityEngine;

public sealed class CombatService
{
    private readonly EnemyDefinition[] enemyDefinitions;
    private readonly StatsService statsService;
    private readonly LootService lootService;
    private readonly InventoryService inventoryService;

    private readonly int healthPerLevel;

    private int currentEnemyLevel = 1;

    public EnemyModel CurrentEnemy { get; private set; }

    public event Action<EnemyModel> EnemySpawned;
    public event Action<EnemyModel, int> EnemyDamaged;
    public event Action<EnemyModel> EnemyKilled;
    public event Action<Item> LootDropped;
    public event Action<string> CombatMessage;

    public CombatService(
        EnemyDefinition[] enemyDefinitions,
        StatsService statsService,
        LootService lootService,
        InventoryService inventoryService,
        int healthPerLevel = 5)
    {
        this.enemyDefinitions = BuildEnemyPool(enemyDefinitions);
        this.statsService = statsService ?? throw new ArgumentNullException(nameof(statsService));
        this.lootService = lootService ?? throw new ArgumentNullException(nameof(lootService));
        this.inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        this.healthPerLevel = Mathf.Max(0, healthPerLevel);

        SpawnEnemy(1);
    }

    public CombatService(
        EnemyDefinition enemyDefinition,
        StatsService statsService,
        LootService lootService,
        InventoryService inventoryService,
        int healthPerLevel = 5)
        : this(
            enemyDefinition != null ? new[] { enemyDefinition } : Array.Empty<EnemyDefinition>(),
            statsService,
            lootService,
            inventoryService,
            healthPerLevel)
    {
    }

    public bool AttackCurrentEnemy()
    {
        if (CurrentEnemy == null)
            return false;

        int damage = Mathf.Max(1, statsService.CalculateDamage());

        CurrentEnemy.TakeDamage(damage);

        EnemyDamaged?.Invoke(CurrentEnemy, damage);

        if (CurrentEnemy.IsDead)
        {
            HandleEnemyKilled(CurrentEnemy);
            SpawnEnemy(currentEnemyLevel + 1);
        }

        return true;
    }

    private void HandleEnemyKilled(EnemyModel enemy)
    {
        EnemyKilled?.Invoke(enemy);

        if (!lootService.TryRollLoot(
                enemy.Definition.LootTable,
                out ItemDefinition lootDefinition))
        {
            CombatMessage?.Invoke("No loot dropped.");
            return;
        }

        bool addResult = inventoryService.TryAddItem(lootDefinition);

        if (!addResult)
        {
            CombatMessage?.Invoke("Inventory is full.");
            return;
        }

        Item droppedItem = FindInventoryItem(lootDefinition);
        LootDropped?.Invoke(droppedItem);
        CombatMessage?.Invoke($"Loot dropped: {lootDefinition.DisplayName}");
    }

    private Item FindInventoryItem(ItemDefinition definition)
    {
        foreach (Item item in inventoryService.Model.Items)
        {
            if (item.Definition == definition)
                return item;
        }

        return null;
    }

    private void SpawnEnemy(int level)
    {
        currentEnemyLevel = Mathf.Max(1, level);

        EnemyDefinition enemyDefinition = GetEnemyDefinitionForLevel(currentEnemyLevel);

        int maxHealth = enemyDefinition.BaseHealth +
                        ((currentEnemyLevel - 1) * healthPerLevel);

        CurrentEnemy = new EnemyModel(
            enemyDefinition,
            currentEnemyLevel,
            maxHealth);

        EnemySpawned?.Invoke(CurrentEnemy);
    }

    private EnemyDefinition GetEnemyDefinitionForLevel(int level)
    {
        int index = (Mathf.Max(1, level) - 1) % enemyDefinitions.Length;
        return enemyDefinitions[index];
    }

    private static EnemyDefinition[] BuildEnemyPool(EnemyDefinition[] definitions)
    {
        if (definitions == null || definitions.Length == 0)
            throw new ArgumentException("At least one enemy definition is required.", nameof(definitions));

        int count = 0;

        foreach (EnemyDefinition definition in definitions)
        {
            if (definition != null)
                count++;
        }

        if (count == 0)
            throw new ArgumentException("At least one enemy definition is required.", nameof(definitions));

        EnemyDefinition[] result = new EnemyDefinition[count];
        int index = 0;

        foreach (EnemyDefinition definition in definitions)
        {
            if (definition != null)
                result[index++] = definition;
        }

        return result;
    }
}
