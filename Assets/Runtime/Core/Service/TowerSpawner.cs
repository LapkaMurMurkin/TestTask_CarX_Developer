using System.Collections.Generic;

using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class TowerSpawner
    {
        private Dictionary<Tower, TowerView> _towers;

        public TowerSpawner()
        {
            _towers = new Dictionary<Tower, TowerView>();
        }

        public Tower Spawn(TowerConfig config, Vector3 position, Transform parent = null)
        {
            Tower presenter = config.CreatePresenter(position, Quaternion.identity);
            TowerView view = Object.Instantiate(config.ViewPrefab, position, Quaternion.identity, parent);
            view.Initialize(presenter, config.ProjectilePrefab);

            _towers.Add(presenter, view);

            return presenter;
        }

        public void Kill(Tower tower)
        {
            TowerView view = _towers[tower];
            Object.Destroy(view.gameObject);
            _towers.Remove(tower);
        }
    }
}