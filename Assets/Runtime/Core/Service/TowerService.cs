using System.Collections.Generic;

using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class TowerService
    {
        private HashSet<Tower> _activeTowers;
        private TowerSpawner _towerSpawner;
        private TargetingSystem _targetingSystem;
        private DamageSystem _damageSystem;

        public TowerService(TargetingSystem targetingSystem, DamageSystem damageSystem, IReadOnlyList<TowerConfig> initialTowers, Transform spawnPoint, Vector3 spawnOffset)
        {
            _targetingSystem = targetingSystem;
            _damageSystem = damageSystem;
            _activeTowers = new HashSet<Tower>();
            _towerSpawner = new TowerSpawner();

            SpawnInitialTowers(initialTowers, spawnPoint, spawnOffset);
        }

        private void SpawnInitialTowers(IReadOnlyList<TowerConfig> initialTowers, Transform spawnPoint, Vector3 spawnOffset)
        {
            Vector3 spawnPosition = spawnPoint.position;
            foreach (TowerConfig towerConfig in initialTowers)
            {
                Tower newTower = _towerSpawner.Spawn(towerConfig, spawnPosition, spawnPoint);
                newTower.SetTargetingSystem(_targetingSystem);
                newTower.SetDamageSystem(_damageSystem);
                _activeTowers.Add(newTower);
                spawnPosition += spawnOffset;
            }
        }

        public void Update(float dt)
        {
            foreach (Tower tower in _activeTowers)
                tower.Update(dt);
        }
    }
}