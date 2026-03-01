using System;

using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class Enemy
    {
        private EnemyConfig _enemyConfig;

        private float _maxHealth;
        private float _currentHealth;
        private float _movementSpeed;
        private float _reachDistance;
        private Vector3 _position;
        private Vector3 _velocity;
        private Transform _target;

        private Vector3 _boundsOffset;

        private Action<Enemy> _onDeathAction;

        public Vector3 Position => _position;
        public Vector3 Velocity => _velocity;

        public Vector3 BoundsPosition => _position + _boundsOffset;

        public Enemy(Action<Enemy> onDeathAction)
        {
            _onDeathAction = onDeathAction;
        }

        public void SetBoundsOffset(Vector3 offset)
        {
            _boundsOffset = offset;
        }

        public void Initialize(EnemyConfig enemyConfig, Vector3 position, Transform target)
        {
            _enemyConfig = enemyConfig;
            _maxHealth = _currentHealth = enemyConfig.MaxHealth;
            _movementSpeed = enemyConfig.MovementSpeed;
            _reachDistance = enemyConfig.ReachDistance;
            _position = position;
            _target = target;
        }

        public void Update(float dt)
        {
            if (_target)
            {
                Vector3 directionToTarget = _target.position - _position;
                _velocity = directionToTarget.normalized * _movementSpeed;
                _position = Vector3.MoveTowards(_position, _target.position, _movementSpeed * dt);
                directionToTarget = _target.position - _position;
                if (directionToTarget.magnitude <= _reachDistance)
                    Die();
            }
        }

        private void Die()
        {
            _onDeathAction?.Invoke(this);
        }
    }
}