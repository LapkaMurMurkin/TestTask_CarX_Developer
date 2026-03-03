using System;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class GuidedProjectile : Projectile
	{
		private Enemy _target;
		private Vector3 _lastTargetPosition;

		public GuidedProjectile(Action<Projectile> onDeathAction) : base(onDeathAction) { }

/* 		public override void Initialize(Vector3 position, Quaternion rotation, float speed, float damage, float maxLifeTime)
		{
			base.Initialize(position, rotation, speed, damage, maxLifeTime);
			_lastTargetPosition = position;
		} */

		public override void SetContext(ProjectileContext context)
		{
			if (context is GuidedProjectileContext guidedContext)
			{
				_target = guidedContext.Target;
			}
		}

		protected override void Move(float dt)
		{
			if (_target is not null)
			{
				if (_target.IsAlive)
					_lastTargetPosition = _target.BoundsCenter;
				else
					_target = null;
			}

			_position = Vector3.MoveTowards(_position, _lastTargetPosition, _speed * dt);

			if (_position == _lastTargetPosition)
				Die();
		}
	}
}