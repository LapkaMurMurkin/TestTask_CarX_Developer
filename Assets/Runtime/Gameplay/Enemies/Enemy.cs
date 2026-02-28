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
        private Transform _target;

        private Action<Enemy> _onDeathAction;

        public Enemy(Action<Enemy> onDeathAction)
        {
            _onDeathAction = onDeathAction;
        }

        public void Initialize(EnemyConfig enemyConfig, Vector3 spawnPosition, Transform target)
        {
            _enemyConfig = enemyConfig;
            _maxHealth = _currentHealth = enemyConfig.MaxHealth;
            _movementSpeed = enemyConfig.MovementSpeed;
            _reachDistance = enemyConfig.ReachDistance;
            _position = spawnPosition;
            _target = target;
        }

        public void Update(float dt)
        {
            _position = Vector3.MoveTowards(_position, _target.position, _movementSpeed * dt);
            float distanceToTarget = Vector3.Distance(_position, _target.position);
            if (distanceToTarget <= _reachDistance)
                Die();
        }

        private void Die()
        {
            _onDeathAction?.Invoke(this);
        }
    }
}