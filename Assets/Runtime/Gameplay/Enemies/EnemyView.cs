using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class EnemyView : MonoBehaviour
    {
        private Enemy _presenter;

        public void Initialize(Enemy presenter)
        {
            _presenter = presenter;
        }
    }
}