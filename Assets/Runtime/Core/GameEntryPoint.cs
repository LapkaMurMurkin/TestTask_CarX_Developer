using TestTask_CarX_Developer.ScriptableObjects;

using UnityEngine;

namespace TestTask_CarX_Developer
{
    public class GameEntryPoint : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private GameSettings _gameSettings;
        [SerializeField] private Transform _towersSpawnPoint;
        [SerializeField] private Vector3 _towersSpawnOffset;
        [SerializeField] private Transform _enemySpawnPoint;
        [SerializeField] private Transform _enemyTargetPoint;

        private EnemyService _enemyService;
        private TargetingSystem _targetingSystem;
        private DamageSystem _damageSystem;
        private TowerService _towerService;

        private void Awake()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            _enemyService = new EnemyService(_gameSettings.Enemy,
                                             _enemySpawnPoint,
                                             _enemyTargetPoint,
                                             _gameSettings.SpawnInterval);

            _targetingSystem = new TargetingSystem(_enemyService.ActiveEnemies);
            _damageSystem = new DamageSystem(_enemyService.ColliderToEnemyMap);
            _towerService = new TowerService(_targetingSystem,
                                             _damageSystem,
                                             _gameSettings.InitialTowers,
                                             _towersSpawnPoint,
                                             _towersSpawnOffset);
        }

        private void DisposeGame()
        {

        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _enemyService.Update(dt);
            _towerService.Update(dt);
        }

        private void OnDestroy()
        {
            DisposeGame();
        }
    }
}