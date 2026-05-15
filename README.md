# Azulon Test Task

Unity prototype for a small clicker RPG loop with data-driven inventory, equipment, combat, loot, and stat systems.

## Overview

The player clicks enemies in the scene to deal damage. Defeated enemies roll loot from their configured loot tables, and dropped items are added to the inventory when there is free space. Equipment items can be selected, inspected, equipped, and unequipped. Equipped items are removed from the inventory while equipped, returned to the inventory when unequipped, and contribute modifiers to player stats.

The project is built around ScriptableObject configs and small runtime services so new content can be added without changing gameplay code.

## Main Systems

### Configs

Config assets live under `Assets/Configs`.

- `ItemDefinition` and `EquipmentItemDefinition` describe inventory items.
- `EquipmentSlot` and `EquipmentSlotType` define equip targets.
- `PlayerStat` defines base stat values, such as click damage and crit stats.
- `EnemyDefinition` defines enemy name, icon, base health, and loot table.
- `LootTableDefinition` defines weighted item drops.
- `InventoryItemDatabase` lists available item definitions for catalog/inventory workflows.

### Runtime Models

Runtime models live under `Assets/Scripts/Runtime`.

- `Item` represents an item stack instance.
- `InventoryModel<T>` stores runtime inventory entries.
- `EquipmentModel` tracks equipped items by slot.
- `EnemyModel` stores current enemy state and health.

### Services

Service classes contain gameplay rules.

- `InventoryService` adds/removes item stacks and raises inventory events.
- `EquipmentService` moves items between inventory and equipment slots.
- `StatsService` calculates final stat values from base `PlayerStat` assets plus equipped item modifiers.
- `CombatService` handles enemy spawning, click damage, kill detection, and loot drops.
- `LootService` rolls item drops from loot tables.
- `CatalogService` exposes available items and adds selected catalog items to inventory.

### Controllers and Views

Controllers connect services to scene views.

- `GameBootstrapper` creates models/services and injects dependencies.
- `InventoryScreenController` coordinates inventory, equipment, and item details.
- `CombatScreenController` connects enemy clicks to combat.
- `InventoryView`, `EquipmentView`, `ItemDetailsView`, `EnemyView`, and `PlayerStatsView` render the current state.

`EnemyView` is world-space: it uses a `SpriteRenderer`, a `Collider2D`, and a SpriteRenderer-based health bar. It does not require a canvas or UI button.

## Gameplay Flow

1. Player clicks the enemy sprite.
2. `EnemyView` raises a click event.
3. `CombatScreenController` calls `CombatService.AttackCurrentEnemy`.
4. `StatsService` calculates current click damage from player stats and equipment.
5. Enemy health is reduced.
6. On death, `CombatService` rolls loot and adds it through `InventoryService`.
7. The player can equip loot from the inventory.
8. Equipped items disappear from inventory, appear in equipment slots, and update player stats.
9. Unequipped items return to inventory.

## Adding New Content

### Add a New Equipment Item

1. Create or duplicate an `EquipmentItemDefinition` asset.
2. Set `Id`, `DisplayName`, `Icon`, `MaxStack`, and `Type`.
3. Assign the target `EquipmentSlotType`.
4. Add stat modifiers in `EquipmentStats`.
5. Add the item to `InventoryItemDatabase`.
6. Optionally add it to one or more `LootTableDefinition` assets.

The item can now drop, appear in inventory, be equipped, and modify player stats.

### Add a New Enemy

1. Create or duplicate an `EnemyDefinition` asset.
2. Set `DisplayName`, `BaseHealth`, `Icon`, and `LootTable`.
3. Add the enemy definition to `GameBootstrapper.enemyDefinitions`.

The combat service cycles through the configured enemy definitions during gameplay.

### Add a New Stat

1. Create a `PlayerStat` asset.
2. Set its `DisplayName` and `InitialValue`.
3. Add modifiers for that stat to equipment items.
4. Add the stat to `PlayerStatsView.stats` if it should be shown in the equipment panel.

`StatsService.CalculateStatValue` will sum the base value and all equipped modifiers for that stat.

## Scene Setup

The main scene is `Assets/Scenes/SampleScene.unity`.

Important scene references:

- `GameBootstrapper` should reference equipment slots, enemy definitions, player stat assets, item database, and controllers.
- `InventoryScreenController` should reference `InventoryView`, `EquipmentView`, and `ItemDetailsView`.
- `CombatScreenController` should reference `EnemyView`.
- `PlayerStatsView` should be placed on the equipment panel and configured with the stats to display.

## Notes

- The project favors data-driven content through ScriptableObjects.
- Runtime services are separated from MonoBehaviour views/controllers.
- Equipment changes immediately refresh inventory, equipment slots, HUD damage, and player stat display.
