using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class ProjectileView : MonoBehaviour
    {
        private Projectile _presenter;

        public void Initialize(Projectile presenter)
        {
            _presenter = presenter;
        }

        public void Update()
        {
            if (_presenter == null)
                return;

            this.transform.position = _presenter.Position;
            this.transform.rotation = _presenter.Rotation;
        }
    }
}