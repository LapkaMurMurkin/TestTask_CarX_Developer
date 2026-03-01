
using System.Collections.Generic;

using TestTask_CarX_Developer.ScriptableObjects;
using TestTask_CarX_Developer.Templates;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class EnemySpawner
    {
        private ObjectPool<Enemy> _pool;
        private Dictionary<Enemy, EnemyView> _activeViews;
        private List<Enemy> _toRelease;

        public IReadOnlyCollection<Enemy> ActiveEnemies => _pool.ActiveObjects;

        public EnemySpawner()
        {
            _pool = new ObjectPool<Enemy>(() => new Enemy(Kill));
            _activeViews = new Dictionary<Enemy, EnemyView>();
            _toRelease = new List<Enemy>();
        }

        public void Update(float dt)
        {
            foreach (Enemy enemy in _pool.ActiveObjects)
                enemy.Update(dt);

            ProcessReleases();
        }

        public Enemy Spawn(EnemyConfig enemyConfig, Transform spawnPoint, Transform target)
        {
            Enemy presenter = _pool.Get();
            presenter.Initialize(enemyConfig, spawnPoint.position, target);

            if (_activeViews.ContainsKey(presenter))
            {// reset View
                EnemyView view = _activeViews[presenter];
                view.transform.position = spawnPoint.position;
                view.gameObject.SetActive(true);
            }
            else
            {// create View
                EnemyView view = UnityEngine.Object.Instantiate(enemyConfig.ViewPrefab, spawnPoint.position, Quaternion.identity, spawnPoint);
                view.Initialize(presenter);
                _activeViews[presenter] = view;
            }

            return presenter;
        }

        public void Kill(Enemy enemy)
        {
            _toRelease.Add(enemy);
        }

        private void ProcessReleases()
        {
            foreach (var enemy in _toRelease)
            {
                if (_activeViews.TryGetValue(enemy, out var view))
                    view.gameObject.SetActive(false);

                _pool.Release(enemy);
            }

            _toRelease.Clear();
        }
    }
}