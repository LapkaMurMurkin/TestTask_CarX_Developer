using System;

using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CannonTower : Tower
	{
		private float _shootPointAimAngleTreshhold;
		private float _shootPointAimSpeed;
		private bool _isTargetAimed;

		private Vector3 _ballisticProjectileGravity;

		public bool IsBallisticMode { get; set; }

		public CannonTower(CannonTowerConfig towerConfig, Vector3 startPosition, Quaternion startRotation) : base(towerConfig, startPosition, startRotation)
		{
			_shootPointAimSpeed = towerConfig.ShootPointAimAngleSpeed;
			_shootPointAimAngleTreshhold = towerConfig.ShootPoitnAimAngleTreshhold;
			_ballisticProjectileGravity = Vector3.down * towerConfig.BallisticProjectileGravity;
		}

		protected override Projectile CreateProjectile(Action<Projectile> onRelease)
		{
			CannonProjectile projectile = new CannonProjectile(onRelease, IsBallisticMode, _ballisticProjectileGravity);
			return projectile;
		}

		public override void Update(float dt)
		{
			_shootTimer.Update(dt);
			_projectileSpawner.Update(dt);
			_isTargetAimed = false;

			if (TryFindTarget() is false)
				return;

			Vector3 interceptionPoint;

			if (IsBallisticMode)
			{
				if (TryBallisticAimEnemy(out interceptionPoint, out Vector3 launchVelocity) is false)
					return;

				SmoothAimAtTarget(launchVelocity, _shootPointAimSpeed * dt);
			}
			else
			{
				if (TryAimEnemy(out interceptionPoint) is false)
					return;

				SmoothAimAtTarget(interceptionPoint - _barrel, _shootPointAimSpeed * Time.deltaTime);
			}

			if (_isTargetAimed)
				TryShot();
		}

		protected bool TryBallisticAimEnemy(out Vector3 interceptionPoint, out Vector3 launchVelocity)
		{
			return _targetingSystem.FindBallisticInterceptionPoint(_closestEnemy.BoundsCenter,
																   _shootPointPosition,
																   _closestEnemy.Velocity,
																   _projectileSpeed,
																   _ballisticProjectileGravity,
																   out interceptionPoint,
																   out launchVelocity);
		}

		protected virtual bool TryAimEnemy(out Vector3 interceptionPoint)
		{
			return _targetingSystem.GetInterceptionPoint(_closestEnemy.BoundsCenter, _position, _closestEnemy.Velocity, _projectileSpeed, out interceptionPoint);
		}

		protected void SmoothAimAtTarget(Vector3 lookRotation, float rotationSpeed)
		{
			Quaternion targetRotation = Quaternion.LookRotation(lookRotation);
			_shootPointRotation = Quaternion.RotateTowards(_shootPointRotation, targetRotation, rotationSpeed);
			_shootPointPosition = _barrel + _shootPointRotation * Vector3.forward * _barrelLength;
			float angleToTarget = Quaternion.Angle(_shootPointRotation, targetRotation);
			_isTargetAimed = angleToTarget <= _shootPointAimAngleTreshhold;

			/* 			_shootPointRotation = Quaternion.LookRotation(target - _shootPointPosition);
						_shootPointPosition = _barrel + _shootPointRotation * Vector3.forward * _barrelLength;

						_shootPointRotation = Quaternion.RotateTowards(_shootPointRotation, targetRotation, rotationSpeed);
						float angleToTarget = Quaternion.Angle(_shootPointRotation, targetRotation);
						_isTargetAimed = angleToTarget <= _shootPointAimAngleTreshhold; */
		}
	}
}