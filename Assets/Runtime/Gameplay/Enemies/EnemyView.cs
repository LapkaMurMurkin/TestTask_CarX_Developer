using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class EnemyView : MonoBehaviour
    {
        private Enemy _presenter;

        [SerializeField] private Collider _collider;

        public void Initialize(Enemy presenter)
        {
            _presenter = presenter;
            _presenter.SetBoundsOffset(_collider.bounds.center - this.transform.position);
        }

        private void Update()
        {
            this.transform.position = _presenter.Position;
        }
    }
}