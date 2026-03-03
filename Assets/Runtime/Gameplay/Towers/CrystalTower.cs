using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CrystalTower : Tower
	{
		public CrystalTower(TowerConfig towerConfig, Vector3 startPosition, Quaternion startRotation) : base(towerConfig, startPosition, startRotation) { }

		protected override ProjectileContext CreateProjectileContext()
		{
			return new GuidedProjectileContext
			{
				Target = _closestEnemy
			};
		}
	}
}