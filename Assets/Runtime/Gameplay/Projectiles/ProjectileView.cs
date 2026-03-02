using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class ProjectileView : MonoBehaviour
    {
        private Projectile _presenter;
        [SerializeField] ParticleSystem _vfx;

        public void Initialize(Projectile presenter)
        {
            _presenter = presenter;
            Update();
        }

        public void Update()
        {
            this.transform.position = _presenter.Position;
            this.transform.rotation = _presenter.Rotation;
        }

        private void OnDisable()
        {
            if (_vfx)
                _vfx.Clear(true);
        }

        private void OnTriggerEnter(Collider collider)
        {
            _presenter.TryDealDamage(collider);
        }
    }
}