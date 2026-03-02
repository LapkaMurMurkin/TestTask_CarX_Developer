using System;

using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CrystalTower : Tower
	{
		public CrystalTower(TowerConfig towerConfig, Vector3 startPosition, Quaternion startRotation) : base(towerConfig, startPosition, startRotation)
		{
			ProjectileSpawned += SetTarget;
		}

		protected override Projectile CreateProjectile(Action<Projectile> onRelease)
		{
			GuidedProjectile projectile = new GuidedProjectile(onRelease);
			return new GuidedProjectile(onRelease);
		}

		private void SetTarget(Projectile projectile)
		{
			if (projectile is GuidedProjectile gProjectile)
				gProjectile.SetTarget(_closestEnemy);
		}
	}
}