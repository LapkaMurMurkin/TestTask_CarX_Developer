using System.Collections.Generic;

using TestTask_CarX_Developer.Templates;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class TowerView : MonoBehaviour
    {
        private Tower _presenter;

        [SerializeField] private ProjectileView _projectilePrefab;
        [SerializeField] private Transform _towerYRotation;
        [SerializeField] private Transform _towerXRotation;
        [SerializeField] private Transform _shootPoint;
        [SerializeField] private float _rotationSpeed;

        private ObjectPool<ProjectileView> _viewPool;
        private Dictionary<Projectile, ProjectileView> _activeViews;

        public void Initialize(Tower presenter)
        {
            _presenter = presenter;
            _viewPool = new ObjectPool<ProjectileView>(
                createFunc: CreateView,
                onGet: view => view.gameObject.SetActive(true),
                onRelease: view => view.gameObject.SetActive(false)
            );
            _activeViews = new Dictionary<Projectile, ProjectileView>();

            _presenter.SetShootPoint(_shootPoint.position, _shootPoint.rotation);

            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            _presenter.ProjectileSpawned += AddProjectileView;
            _presenter.ProjectileDestroyed += RemoveProjectileView;
        }

        private void Unsubscribe()
        {
            _presenter.ProjectileSpawned -= AddProjectileView;
            _presenter.ProjectileDestroyed -= RemoveProjectileView;
        }

        protected void Update()
        {
            Quaternion shootPointRotation = _presenter.ShootPointRotation;
            Vector3 eulerAngles = shootPointRotation.eulerAngles;
            _towerYRotation.localRotation = Quaternion.Euler(0, eulerAngles.y, 0);
            _towerXRotation.localRotation = Quaternion.Euler(eulerAngles.x, 0, 0);
        }

        private ProjectileView CreateView()
        {
            return MonoBehaviour.Instantiate(_projectilePrefab);
        }

        private void AddProjectileView(Projectile projectile)
        {
            ProjectileView view = _viewPool.Get();
            _activeViews[projectile] = view;
            view.Initialize(projectile);
        }

        private void RemoveProjectileView(Projectile projectile)
        {
            if (_activeViews.TryGetValue(projectile, out ProjectileView view))
            {
                _viewPool.Release(view);
                _activeViews.Remove(projectile);
            }
        }
    }
}