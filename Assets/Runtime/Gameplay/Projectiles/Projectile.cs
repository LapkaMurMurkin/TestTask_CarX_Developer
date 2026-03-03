using System;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public abstract class Projectile
    {
        protected Vector3 _position;
        protected Quaternion _rotation;
        protected float _speed;
        protected float _damage;
        protected float _maxLifeTime;
        protected float _currentLifetime;

        private DamageSystem _damageSystem;

        protected Action<Projectile> _onDeathAction;

        public Vector3 Position => _position;
        public Quaternion Rotation => _rotation;
        public float Speed => _speed;
        public float Damage => _damage;

        public Projectile(Action<Projectile> onDeathAction)
        {
            _onDeathAction = onDeathAction;
        }

        public void SetDamageSystem(DamageSystem damageSystem) => _damageSystem = damageSystem;
        public abstract void SetContext(ProjectileContext context);

        public virtual void Initialize(Vector3 position, Quaternion rotation, float speed, float damage, float maxLifeTime)
        {
            _position = position;
            _rotation = rotation;
            _speed = speed;
            _damage = damage;
            _maxLifeTime = maxLifeTime;
        }

        public void Update(float dt)
        {
            Move(dt);
            _currentLifetime += dt;
            if (_position.y < -1 || _currentLifetime >= _maxLifeTime)
                Die();
        }

        protected abstract void Move(float dt);

        public bool TryDealDamage(Collider collider)
        {
            if (_damageSystem.TryDealDamage(collider, _damage))
            {
                Die();
                return true;
            }

            return false;
        }


        protected void Die()
        {
            _currentLifetime = 0;
            _onDeathAction?.Invoke(this);
        }
    }
}