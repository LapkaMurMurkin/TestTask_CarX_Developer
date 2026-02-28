
using System.Collections.Generic;

using TestTask_CarX_Developer.ScriptableObjects;
using TestTask_CarX_Developer.Template;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class EnemySpawner
    {
        private ObjectPool<Enemy> _enemiesPool;
        private Dictionary<Enemy, EnemyView> _activeViews;
        private List<Enemy> _enemiesToRelease;

        public IReadOnlyCollection<Enemy> ActiveEnemies => _enemiesPool.ActiveObjects;

        public EnemySpawner()
        {
            _enemiesPool = new ObjectPool<Enemy>(() => new Enemy(Kill));
            _activeViews = new Dictionary<Enemy, EnemyView>();
            _enemiesToRelease = new List<Enemy>();
        }

        public Enemy Spawn(EnemyConfig enemyConfig, Transform spawnPoint, Transform target)
        {
            Enemy presenter = _enemiesPool.Get();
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
            _enemiesToRelease.Add(enemy);
        }

        public void ProcessReleases()
        {
            foreach (var enemy in _enemiesToRelease)
            {
                if (_activeViews.TryGetValue(enemy, out var view))
                    view.gameObject.SetActive(false);

                _enemiesPool.Release(enemy);
            }

            _enemiesToRelease.Clear();
        }
    }
}