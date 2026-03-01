
using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    public abstract class TowerConfig : ScriptableObject
    {
        [field: SerializeField] public TowerView ViewPrefab { get; private set; }
        [field: SerializeField] public float ShootInterval { get; private set; } = 1;
        [field: SerializeField] public float ShootRange { get; private set; } = 10;
        [field: SerializeField] public float ProjectileSpeed { get; private set; } = 20;
        [field: SerializeField] public float ProjectileDamage { get; private set; } = 5;
        [field: SerializeField] public float ShootPointPointingSpeed { get; private set; } = 30; // angles
        [field: SerializeField] public float ShootAngleTreshhold { get; private set; } = 5; // angles

        public abstract Tower CreatePresenter(Vector3 position, Quaternion rotation);
    }
}