
using UnityEngine;

namespace TestTask_CarX_Developer
{
    public abstract class Tower
    {
        protected TowerModel _model;

        public Tower(Vector3 startPosition, float shootInterval, float shootRange)
        {
            _model = new TowerModel();
            _model.Position = startPosition;
            _model.ShootInterval = shootInterval;
            _model.ShootRange = shootRange;
        }

        public abstract void Update(float dt);
    }
}