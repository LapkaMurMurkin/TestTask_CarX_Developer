using System;

using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    [CreateAssetMenu(fileName = "CrystalTowerConfig", menuName = "ScriptableObjects/TowerConfig/CrystalTowerConfig")]
    public class CrystalTowerConfig : TowerConfig
    {
        public override Tower CreateTower(Vector3 position, Quaternion rotation)
        {
            return new CrystalTower(this, position, rotation);
        }

        public override Projectile CreateProjectile(Action<Projectile> onRelease)
        {
            return new GuidedProjectile(onRelease);
        }
    }
}