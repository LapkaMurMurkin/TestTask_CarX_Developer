
using System;

using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    public abstract class TowerConfig : ScriptableObject
    {
        [field: SerializeField] public TowerView ViewPrefab { get; private set; }
        [field: SerializeField] public ProjectileView ProjectilePrefab { get; private set; }
        [field: SerializeField] public float ShootInterval { get; private set; } = 1;
        [field: SerializeField] public float ShootRange { get; private set; } = 10;
        [field: SerializeField] public float ProjectileSpeed { get; private set; } = 20;
        [field: SerializeField] public float ProjectileDamage { get; private set; } = 5;
        [field: SerializeField] public float ProjectileMaxLifeTime { get; private set; } = 5;

        public abstract Tower CreateTower(Vector3 position, Quaternion rotation);
        public abstract Projectile CreateProjectile(Action<Projectile> onRelease);
    }
}