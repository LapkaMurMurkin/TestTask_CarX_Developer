
using System;

using TestTask_CarX_Developer.ScriptableObjects;
using TestTask_CarX_Developer.Templates;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public abstract class Tower
    {
        protected TowerConfig _towerConfig;

        protected Vector3 _position;
        protected Quaternion _rotation;
        protected Vector3 _shootPointPosition;
        protected Quaternion _shootPointRotation;
        protected float _shootInterval;
        protected float _shootRange;
        protected float _projectileSpeed;
        protected float _projectileDamage;
        protected float _projectileMaxLifeTime;

        protected Vector3 _barrel;
        protected float _barrelLength;

        protected TargetingSystem _targetingSystem;
        protected DamageSystem _damageSystem;
        protected Enemy _closestEnemy;

        protected ProjectileSpawner _projectileSpawner;
        protected Timer _shootTimer;

        public Vector3 ShootPointPosition => _shootPointPosition;
        public Quaternion ShootPointRotation => _shootPointRotation;

        public event Action<Projectile> ProjectileSpawned;
        public event Action<Projectile> ProjectileDestroyed
        {
            add => _projectileSpawner.ProjectileReleased += value;
            remove => _projectileSpawner.ProjectileReleased -= value;
        }

        public Tower(TowerConfig towerConfig, Vector3 startPosition, Quaternion startRotation)
        {
            _position = startPosition;
            _rotation = startRotation;
            _shootInterval = towerConfig.ShootInterval;
            _shootRange = towerConfig.ShootRange;
            _projectileSpeed = towerConfig.ProjectileSpeed;
            _projectileDamage = towerConfig.ProjectileDamage;
            _projectileMaxLifeTime = towerConfig.ProjectileMaxLifeTime;

            _projectileSpawner = new ProjectileSpawner(towerConfig.CreateProjectile);
            _shootTimer = new Timer(_shootInterval, _shootInterval);
        }

        public void SetTargetingSystem(TargetingSystem targetingSystem) => _targetingSystem = targetingSystem;
        public void SetDamageSystem(DamageSystem damageSystem) => _damageSystem = damageSystem;
        public void SetShootPoint(Vector3 position, Quaternion rotation)
        {
            _shootPointPosition = position;
            _shootPointRotation = rotation;
            _barrel = VectorMath.ClosestPointToLine(_position, Vector3.up, _shootPointPosition, -(_shootPointRotation * Vector3.forward));
            _barrelLength = (_shootPointPosition - _barrel).magnitude;
        }

        public virtual void Update(float dt)
        {
            _shootTimer.Update(dt);
            _projectileSpawner.Update(dt);

            if (TryFindTarget() is false)
                return;

            AimAtTarget(_closestEnemy.Position);

            TryShot();
        }

        protected virtual bool TryFindTarget()
        {
            _closestEnemy = _targetingSystem.GetClosestEnemy(_position);
            if (_closestEnemy is null)
                return false;

            if (Vector3.Distance(_position, _closestEnemy.Position) > _shootRange)
                return false;

            return true;
        }

        protected void AimAtTarget(Vector3 target)
        {
            _shootPointRotation = Quaternion.LookRotation(target - _shootPointPosition);
            _shootPointPosition = _barrel + _shootPointRotation * Vector3.forward * _barrelLength;
        }

        protected Projectile TryShot()
        {
            if (_shootTimer.IsFinished is false)
                return null;

            Projectile projectile = _projectileSpawner.Spawn(_shootPointPosition, _shootPointRotation, _projectileSpeed, _projectileDamage, _projectileMaxLifeTime);
            projectile.SetDamageSystem(_damageSystem);
            projectile.SetContext(CreateProjectileContext());
            ProjectileSpawned?.Invoke(projectile);
            _shootTimer.HardReset();
            return projectile;
        }

        protected abstract ProjectileContext CreateProjectileContext();
    }
}