using System;

using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    [CreateAssetMenu(fileName = "CannonTowerConfig", menuName = "ScriptableObjects/TowerConfig/CannonTowerConfig")]
    public class CannonTowerConfig : TowerConfig
    {
        [field: SerializeField] public float ShootPointAimAngleSpeed { get; private set; } = 30;
        [field: SerializeField] public float ShootPoitnAimAngleTreshhold { get; private set; } = 5;
        //[field: SerializeField] public float BallisticProjectileSpeed { get; private set; } = 10;
        [field: SerializeField] public float BallisticProjectileGravity { get; private set; } = 10;

        public override Tower CreateTower(Vector3 position, Quaternion rotation)
        {
            return new CannonTower(this, position, rotation);
        }

        public override Projectile CreateProjectile(Action<Projectile> onRelease)
        {
            return new CannonProjectile(onRelease);
        }
    }
}