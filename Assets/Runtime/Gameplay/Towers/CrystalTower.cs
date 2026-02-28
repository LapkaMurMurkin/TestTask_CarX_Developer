using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CrystalTower : Tower
	{
        public CrystalTower(Vector3 position, float shootInterval, float shootRange) : base(position, shootInterval, shootRange)
        {
        }

        public override void Update(float dt)
		{
/* 			if (m_projectilePrefab == null)
				return;
 */
/* 			foreach (var monster in FindObjectsOfType<Monster>())
			{
				if (Vector3.Distance(transform.position, monster.transform.position) > m_range)
					continue;

				if (m_lastShotTime + m_shootInterval > Time.time)
					continue;

				// shot
				var projectile = Instantiate(m_projectilePrefab, transform.position + Vector3.up * 1.5f, Quaternion.identity) as GameObject;
				var projectileBeh = projectile.GetComponent<GuidedProjectile>();
				projectileBeh.m_target = monster.gameObject;

				m_lastShotTime = Time.time;
			} */
		}
	}
}