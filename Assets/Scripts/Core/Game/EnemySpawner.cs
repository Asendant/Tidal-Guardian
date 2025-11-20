using System.Collections.Generic;
using Core.Enemies;
using UnityEngine;

namespace Core.Game
{
    /// <summary>
    /// Handles the spawning of enemy entities using a heat map system.
    /// </summary>
    public class EnemySpawner
    {
        private readonly SpawnHeatMap _spawnHeatMap;
        private readonly List<GameObject> _enemyPrefabs;
        private readonly Transform _spawnParent;

        /// <summary>
        /// Initializes a new instance of the EnemySpawner class.
        /// </summary>
        /// <param name="spawnHeatMap">The heat map used for spawn position selection.</param>
        /// <param name="enemyPrefabs">The list of enemy prefabs that can be spawned.</param>
        /// <param name="spawnParent">The parent transform for spawned enemies.</param>
        public EnemySpawner(SpawnHeatMap spawnHeatMap, List<GameObject> enemyPrefabs, Transform spawnParent)
        {
            _spawnHeatMap = spawnHeatMap;
            _enemyPrefabs = enemyPrefabs;
            _spawnParent = spawnParent;
        }

        /// <summary>
        /// Spawns a single enemy at a position determined by the heat map.
        /// </summary>
        /// <returns>The spawned Enemy component, or null if spawning failed.</returns>
        public Enemy SpawnEnemy()
        {
            if (_enemyPrefabs == null || _enemyPrefabs.Count == 0)
            {
                Debug.LogError("No enemies in the potential enemies list.");
                return null;
            }

            Vector2 spawnPosition = _spawnHeatMap.SelectSpawnPosition();
            GameObject enemyPrefab = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Count)];
            
            Transform parent = _spawnParent != null ? _spawnParent : null;
            GameObject enemyObject = Object.Instantiate(enemyPrefab, spawnPosition, Quaternion.identity, parent);
            
            Enemy enemy = enemyObject.GetComponent<Enemy>();
            if (enemy == null)
            {
                Debug.LogWarning($"Spawned enemy {enemyObject.name} does not have an Enemy component.");
            }

            _spawnHeatMap.IncreaseHeatAtPosition(spawnPosition);

            return enemy;
        }
    }
}

