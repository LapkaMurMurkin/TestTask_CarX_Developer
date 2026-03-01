using System.Collections.Generic;

using TestTask_CarX_Developer.Templates;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class TargetingSystem
    {
        private readonly IReadOnlyCollection<Enemy> _activeEnemies;

        public TargetingSystem(IReadOnlyCollection<Enemy> activeEnemies)
        {
            _activeEnemies = activeEnemies;
        }

        public Enemy GetClosestEnemy(Vector3 point)
        {
            float minDistanceSqr = float.MaxValue;
            Enemy closestEnemy = null;

            foreach (Enemy enemy in _activeEnemies)
            {
                Vector3 distance = enemy.Position - point;
                float distanceSqr = distance.sqrMagnitude;

                if (distanceSqr < minDistanceSqr)
                {
                    minDistanceSqr = distanceSqr;
                    closestEnemy = enemy;
                }
            }

            return closestEnemy;
        }

        public bool GetInterceptionPoint(Vector3 targetPosition, Vector3 interceptorPosition, Vector3 targetVelocity, float interceptorSpeed, out Vector3 interceptionPoint)
        {
            return VectorMath.FindInterceptionPoint(targetPosition, interceptorPosition, targetVelocity, interceptorSpeed, out interceptionPoint);
        }
    }
}
