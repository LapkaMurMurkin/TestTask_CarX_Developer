using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CannonTower : Tower
	{
		private float _shootAimAngleTreshhold;
		private float _shootAimAngleTreshholdCos;
		private float _shootPointAimSpeed;
		private bool _isTargetAimed;

		public CannonTower(TowerConfig towerConfig, Vector3 startPosition, Quaternion startRotation) : base(towerConfig, startPosition, startRotation)
		{
			_shootPointAimSpeed = towerConfig.ShootPointPointingSpeed;
			_shootAimAngleTreshhold = towerConfig.ShootAngleTreshhold;
			_shootAimAngleTreshholdCos = Mathf.Cos(_shootAimAngleTreshhold * Mathf.Deg2Rad);
		}

		public override void Update(float dt)
		{
			_shootTimer.Update(dt);
			_projectileSpawner.Update(dt);

			if (TryAimEnemy(out Vector3 interceptionPoint) is false)
				return;

			SmoothAimAtTarget(interceptionPoint, _shootPointAimSpeed * dt);

			if (_isTargetAimed)
				TryShot();
		}

		protected void SmoothAimAtTarget(Vector3 target, float speed)
		{
			Quaternion targetRotation = Quaternion.LookRotation(target - _shootPointPosition);
			_shootPointRotation = Quaternion.RotateTowards(_shootPointRotation, targetRotation, speed);
			Vector3 currentDirection = _shootPointRotation * Vector3.forward;
			Vector3 targetDirection = (target - _shootPointPosition).normalized;
			_isTargetAimed = Vector3.Dot(currentDirection, targetDirection) >= _shootAimAngleTreshholdCos;
		}
	}
}