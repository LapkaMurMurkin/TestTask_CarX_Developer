using UnityEngine;

namespace TestTask_CarX_Developer
{
	public class CannonTower : Tower
	{
		public CannonTower(Vector3 position, float shootInterval, float shootRange) : base(position, shootInterval, shootRange)
		{
			
		}


		public override void Update(float dt)
		{
			/* 			if (m_projectilePrefab == null || m_shootPoint == null)
							return; */
			/* 
						foreach (var monster in FindObjectsOfType<Monster>())
						{
							if (Vector3.Distance(transform.position, monster.transform.position) > m_range)
								continue;

							if (m_lastShotTime + m_shootInterval > Time.time)
								continue;

							// shot
							Instantiate(m_projectilePrefab, m_shootPoint.position, m_shootPoint.rotation);

							m_lastShotTime = Time.time;
						} */
		}
	}
}