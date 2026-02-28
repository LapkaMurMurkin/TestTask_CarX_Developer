using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    [CreateAssetMenu(fileName = "CrystalTowerConfig", menuName = "ScriptableObjects/TowerConfig/CrystalTowerConfig")]
    public class CrystalTowerConfig : TowerConfig
    {
        public override Tower CreatePresenter(Vector3 position)
        {
            return new CrystalTower(position, ShootInterval, ShootRange);
        }
    }
}