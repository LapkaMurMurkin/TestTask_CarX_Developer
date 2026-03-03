using System;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CannonProjectile : Projectile
	{
		private bool _isBallisticMode;
		private Vector3 _ballisticGravity;
		private Vector3 _ballisticVelocity;

		public CannonProjectile(Action<Projectile> onDeathAction) : base(onDeathAction) { }

		public override void SetContext(ProjectileContext context)
		{
			if (context is CannonProjectileContext cannonContext)
			{
				_isBallisticMode = cannonContext.IsBallisticMode;
				_ballisticGravity = cannonContext.Gravity;
				_ballisticVelocity = _rotation * Vector3.forward * _speed;
			}
		}

		protected override void Move(float dt)
		{
			if (_isBallisticMode)
			{
				_ballisticVelocity += _ballisticGravity * dt;
				_position += _ballisticVelocity * dt;
				//_rotation = Quaternion.LookRotation(_ballisticVelocity);
			}
			else
				_position += _rotation * Vector3.forward * _speed * dt;
		}
	}
}