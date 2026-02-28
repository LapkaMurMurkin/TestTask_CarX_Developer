using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class TowerModel
    {
        public Vector3 Position;
        
        public float ShootInterval = 0.5f;
        public float ShootRange = 4f;

        public GameObject m_projectilePrefab;
        public Transform m_shootPoint;

        public float m_lastShotTime = -0.5f;
    }
}