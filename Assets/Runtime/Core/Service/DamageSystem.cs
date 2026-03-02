using System.Collections.Generic;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class DamageSystem
    {
        private IReadOnlyDictionary<Collider, Enemy> _colliderToEnemyMap;

        public DamageSystem(IReadOnlyDictionary<Collider, Enemy> colliderToEnemyMap)
        {
            _colliderToEnemyMap = colliderToEnemyMap;
        }

        public bool TryDealDamage(Collider collider, float damage)
        {
            if (_colliderToEnemyMap.TryGetValue(collider, out Enemy enemy))
            {
                enemy.TakeDamage(damage);
                return true;
            }

            return false;
        }
    }
}