using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class TowerView : MonoBehaviour
    {
        private Tower _presenter;

        public void Initialize(Tower presenter)
        {
            _presenter = presenter;
        }
    }
}