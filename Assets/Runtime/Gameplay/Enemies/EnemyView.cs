using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class EnemyView : MonoBehaviour
    {
        private Enemy _presenter;

        [field: SerializeField] public Collider Collider { get; private set; }

        public void Initialize(Enemy presenter)
        {
            _presenter = presenter;
            _presenter.SetBoundsOffset(Collider.bounds.center - this.transform.position);
        }

        private void Update()
        {
            this.transform.position = _presenter.Position;
        }
    }
}