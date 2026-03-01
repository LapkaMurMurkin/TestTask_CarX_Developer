using System;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class Projectile
    {
        private Vector3 _position;
        private Quaternion _rotation;
        private float _speed;
        private float _damage;

        private Action<Projectile> _onDeathAction;

        public Vector3 Position => _position;
        public Quaternion Rotation => _rotation;
        public float Speed => _speed;
        public float Damage => _damage;

        public Projectile(Action<Projectile> onDeathAction)
        {
            _onDeathAction = onDeathAction;
        }

        public void Initialize(Vector3 position, Quaternion rotation, float speed, float damage)
        {
            _position = position;
            _rotation = rotation;
            _speed = speed;
            _damage = damage;
        }

        public void Update(float dt)
        {
            _position += _rotation * Vector3.forward * _speed * dt;

            if (Vector3.Distance(Vector3.zero, _position) > 50)
                Die();
        }

        private void Die()
        {
            _onDeathAction?.Invoke(this);
        }
    }
}