using System;
using System.Collections.Generic;

using TestTask_CarX_Developer.Templates;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class ProjectileSpawner
    {
        private ObjectPool<Projectile> _pool;
        private List<Projectile> _toRelease = new();

        public event Action<Projectile> ProjectileReleased;

        public IReadOnlyCollection<Projectile> ActiveProjectiles => _pool.ActiveObjects;

        public ProjectileSpawner(Func<Action<Projectile>, Projectile> createMethod)
        {
            _pool = new ObjectPool<Projectile>(() => createMethod(Release));
        }

        public Projectile Spawn(Vector3 position, Quaternion rotation, float speed, float damage, float maxLifeTime)
        {
            Projectile presenter = _pool.Get();
            presenter.Initialize(position, rotation, speed, damage, maxLifeTime);
            return presenter;
        }

        public void Update(float dt)
        {
            foreach (Projectile projectile in _pool.ActiveObjects)
                projectile.Update(dt);

            ProcessReleases();
        }

        private void Release(Projectile projectile)
        {
            _toRelease.Add(projectile);
        }

        private void ProcessReleases()
        {
            foreach (Projectile projectile in _toRelease)
            {
                _pool.Release(projectile);
                ProjectileReleased?.Invoke(projectile);
            }

            _toRelease.Clear();
        }
    }
}