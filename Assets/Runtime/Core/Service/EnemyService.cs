using System.Collections.Generic;

using TestTask_CarX_Developer.ScriptableObjects;
using TestTask_CarX_Developer.Templates;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class EnemyService
    {
        private EnemyConfig _enemyConfig;
        private Transform _spawnPoint;
        private Transform _target;
        private float _spawnInterval;

        private EnemySpawner _enemySpawner;
        private Timer _spawnTimer;

        public IReadOnlyCollection<Enemy> ActiveEnemies => _enemySpawner.ActiveEnemies;
        public IReadOnlyDictionary<Enemy, EnemyView> EnemyToViewMap => _enemySpawner.EnemyToViewMap;
        public IReadOnlyDictionary<Collider, Enemy> ColliderToEnemyMap => _enemySpawner.ColliderToEnemyMap;

        public EnemyService(EnemyConfig enemyConfig, Transform spawnPoint, Transform target, float spawnInterval)
        {
            _enemyConfig = enemyConfig;
            _spawnPoint = spawnPoint;
            _target = target;
            _spawnInterval = spawnInterval;

            _enemySpawner = new EnemySpawner();
            _spawnTimer = new Timer(_spawnInterval);
        }

        public void Update(float dt)
        {
            _spawnTimer.Update(dt);
            if (_spawnTimer.IsFinished)
            {
                _enemySpawner.Spawn(_enemyConfig, _spawnPoint, _target);
                _spawnTimer.SoftReset();
            }

            _enemySpawner.Update(dt);
        }
    }
}