using System;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CannonProjectile : Projectile
	{
		private Vector3 _ballisticGravity;
		private Vector3 _ballisticVelocity;
		private bool _isBallisticMode;

		public CannonProjectile(Action<Projectile> onDeathAction, bool isBallisticMode, Vector3 ballisticGravity) : base(onDeathAction)
		{
			_isBallisticMode = isBallisticMode;
			_ballisticGravity = ballisticGravity;
		}

		public override void Initialize(Vector3 position, Quaternion rotation, float speed, float damage, float maxLifeTime)
		{
			base.Initialize(position, rotation, speed, damage, maxLifeTime);
			_ballisticVelocity = _rotation * Vector3.forward * _speed;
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