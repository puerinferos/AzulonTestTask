using Runtime;
using UnityEngine;

public sealed class CombatScreenController : MonoBehaviour
{
    [SerializeField] private EnemyView enemyView;

    private CombatService combatService;

    private void OnDestroy()
    {
        if (enemyView != null)
            enemyView.Clicked -= AttackCurrentEnemy;

        Unsubscribe();
    }

    public void Construct(CombatService combatService)
    {
        if (this.combatService != null && enemyView != null)
            enemyView.Clicked -= AttackCurrentEnemy;

        this.combatService = combatService;

        if (enemyView != null)
            enemyView.Clicked += AttackCurrentEnemy;

        Subscribe();

        if (enemyView != null)
            enemyView.Show(combatService.CurrentEnemy);
    }

    public void AttackCurrentEnemy()
    {
        combatService?.AttackCurrentEnemy();
    }

    private void Subscribe()
    {
        if (combatService == null)
            return;

        combatService.EnemySpawned += OnEnemySpawned;
        combatService.EnemyDamaged += OnEnemyDamaged;
    }

    private void Unsubscribe()
    {
        if (combatService == null)
            return;

        combatService.EnemySpawned -= OnEnemySpawned;
        combatService.EnemyDamaged -= OnEnemyDamaged;
    }

    private void OnEnemySpawned(EnemyModel enemy)
    {
        if (enemyView != null)
            enemyView.Show(enemy);
    }

    private void OnEnemyDamaged(EnemyModel enemy, int damage)
    {
        if (enemyView != null)
            enemyView.RefreshHealth(enemy);
    }
}
