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

        private TowerService _towerService;
        private EnemyService _enemyService;

        private void Awake()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            _towerService = new TowerService(_gameSettings.InitialTowers,
                                             _towersSpawnPoint,
                                             _towersSpawnOffset);

            _enemyService = new EnemyService(_gameSettings.Enemy,
                                             _enemySpawnPoint,
                                             _enemyTargetPoint,
                                             _gameSettings.SpawnInterval);
        }

        private void DisposeGame()
        {

        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _towerService.Update(dt);
            _enemyService.Update(dt);
        }

        private void OnDestroy()
        {
            DisposeGame();
        }
    }
}