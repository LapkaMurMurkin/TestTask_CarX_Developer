using System.Collections.Generic;

using UnityEngine;

namespace TestTask_CarX_Developer.ScriptableObjects
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "ScriptableObjects/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [Header("Towers")]
        [SerializeField] private List<TowerConfig> _initialTowers;
        public IReadOnlyList<TowerConfig> InitialTowers => _initialTowers;

        [field: Header("Enemies")]
        [field: SerializeField] public EnemyConfig Enemy { get; private set; }
        [field: SerializeField] public float SpawnInterval { get; private set; }
    }
}