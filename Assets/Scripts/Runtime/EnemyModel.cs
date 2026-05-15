using System;
using Config;
using UnityEngine;

namespace Runtime
{
    public sealed class EnemyModel
    {
        public EnemyDefinition Definition { get; }
        public int Level { get; }
        public int MaxHealth { get; }
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;

        public EnemyModel(
            EnemyDefinition definition,
            int level,
            int maxHealth)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            Level = Mathf.Max(1, level);
            MaxHealth = Mathf.Max(1, maxHealth);
            CurrentHealth = MaxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || IsDead)
                return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        }
    }
}
