
using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    public abstract class TowerConfig : ScriptableObject
    {
        [field: SerializeField] public TowerView ViewPrefab { get; private set; }
        [field: SerializeField] public float ShootInterval { get; private set; } = 1;
        [field: SerializeField] public float ShootRange { get; private set; } = 10;

        public abstract Tower CreatePresenter(Vector3 position);
    }
}