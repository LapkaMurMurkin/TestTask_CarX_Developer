using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    [CreateAssetMenu(fileName = "CannonTowerConfig", menuName = "ScriptableObjects/TowerConfig/CannonTowerConfig")]
    public class CannonTowerConfig : TowerConfig
    {
        public override Tower CreatePresenter(Vector3 position, Quaternion rotation)
        {
            return new CannonTower(this, position, rotation);
        }
    }
}