using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class CannonTowerView : TowerView
    {
        private CannonTower _presenter;

        [SerializeField] private Transform _towerYRotation;
        [SerializeField] private Transform _towerXRotation;
        [SerializeField] private bool _isBallisticMode;

        public bool IsBallisticMode
        {
            get => _isBallisticMode;
            set
            {
                if (_isBallisticMode == value)
                    return;

                _isBallisticMode = value;
                _presenter.IsBallisticMode = value;
            }
        }

        public override void Initialize(Tower presenter, ProjectileView projectilePrefab)
        {
            base.Initialize(presenter, projectilePrefab);

            _presenter = presenter as CannonTower;
            _presenter.IsBallisticMode = _isBallisticMode;
        }

        private void Update()
        {
            Quaternion shootPointRotation = _presenter.ShootPointRotation;
            Vector3 eulerAngles = shootPointRotation.eulerAngles;
            _towerYRotation.localRotation = Quaternion.Euler(0, eulerAngles.y, 0);
            _towerXRotation.localRotation = Quaternion.Euler(eulerAngles.x, 0, 0);
        }

        private void OnValidate()
        {
            if (_presenter != null)
                _presenter.IsBallisticMode = _isBallisticMode;
        }
    }
}