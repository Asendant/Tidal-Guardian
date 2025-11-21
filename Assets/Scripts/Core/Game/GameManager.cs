using System.Collections;
using System.Collections.Generic;
using Core.Enemies;
using UnityEngine;

namespace Core.Game
{
    /// <summary>
    /// Orchestrates the overall game loop by coordinating all game systems.
    /// Implements a singleton pattern for global access.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;

        /// <summary>
        /// Gets the singleton instance of the GameManager.
        /// </summary>
        public static GameManager Instance => _instance;

        [Header("Spawn Settings")]
        [SerializeField] private Transform enemiesParent;
        [SerializeField] private List<GameObject> potentialEnemies;
        [SerializeField] private Vector2 minSpawnPoint = new Vector2(-10f, -10f);
        [SerializeField] private Vector2 maxSpawnPoint = new Vector2(10f, 10f);
        [SerializeField] private float nodeSpacing = 2f;
        [SerializeField] private float heatInfluenceRadius = 5f;
        [SerializeField] private float heatDecayRate = 0.5f;
        [SerializeField] private string enemiesParentName = "Enemies";

        [Header("Wave Settings")]
        [SerializeField] private float baseSpawnInterval = 2f;
        [SerializeField] private float spawnIntervalScaling = 0.1f;
        [SerializeField] private int baseEnemyCount = 5;
        [SerializeField] private float linearGrowthFactor = 2f;
        [SerializeField] private float exponentialGrowthFactor = 1f;
        [SerializeField] private float timeBetweenWaves = 3f;
        [SerializeField] private int damagePerEnemy = 5;

        [Header("Game State")]
        [SerializeField] private bool autoStartGame = true;

        private SpawnHeatMap _spawnHeatMap;
        private WaveCalculator _waveCalculator;
        private EnemySpawner _enemySpawner;
        private WaveManager _waveManager;
        private EnemyTracker _enemyTracker;
        private bool _gameStarted;
        private bool _gameOver;

        /// <summary>
        /// Gets whether the game has started.
        /// </summary>
        public bool IsGameStarted => _gameStarted;

        /// <summary>
        /// Gets whether the game is over.
        /// </summary>
        public bool IsGameOver => _gameOver;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            CreateRequiredObjects();
            InitializeSystems();
        }

        private void Start()
        {
            if (autoStartGame)
            {
                StartGame();
            }
        }

        private void Update()
        {
            if (!_gameStarted || _gameOver) return;

            if (GameStats.IsGameOver())
            {
                HandleGameOver();
                return;
            }

            UpdateGameLoop();
            _spawnHeatMap?.DecayAllHeat(Time.deltaTime);
        }

        /// <summary>
        /// Creates all required GameObjects and components that are needed for the game to function.
        /// </summary>
        private void CreateRequiredObjects()
        {
            if (enemiesParent == null)
            {
                GameObject enemiesParentObject = new GameObject(enemiesParentName);
                enemiesParent = enemiesParentObject.transform;
                enemiesParent.SetParent(transform);
                enemiesParent.localPosition = Vector3.zero;
                Debug.Log($"Created enemies parent GameObject: {enemiesParentName}");
            }

            if (potentialEnemies == null || potentialEnemies.Count == 0)
            {
                Debug.LogWarning("No enemy prefabs assigned to potentialEnemies list. Enemies cannot be spawned until prefabs are assigned.");
            }
        }

        /// <summary>
        /// Validates spawn settings and logs warnings for invalid configurations.
        /// Automatically corrects invalid boundaries by ensuring min < max for both axes.
        /// </summary>
        private void ValidateSpawnSettings()
        {
            if (nodeSpacing <= 0f)
            {
                Debug.LogWarning($"Invalid node spacing ({nodeSpacing}). Must be greater than 0. Using default value of 2.");
                nodeSpacing = 2f;
            }

            bool boundariesCorrected = false;
            Vector2 correctedMin = minSpawnPoint;
            Vector2 correctedMax = maxSpawnPoint;

            if (minSpawnPoint.x > maxSpawnPoint.x)
            {
                float temp = correctedMin.x;
                correctedMin.x = correctedMax.x;
                correctedMax.x = temp;
                boundariesCorrected = true;
            }

            if (minSpawnPoint.y > maxSpawnPoint.y)
            {
                float temp = correctedMin.y;
                correctedMin.y = correctedMax.y;
                correctedMax.y = temp;
                boundariesCorrected = true;
            }

            if (boundariesCorrected)
            {
                Debug.LogWarning($"Invalid spawn boundaries detected. Min: {minSpawnPoint}, Max: {maxSpawnPoint}. " +
                               $"Auto-corrected to Min: {correctedMin}, Max: {correctedMax}. " +
                               "Ensure max values are greater than min values for both X and Y axes.");
                minSpawnPoint = correctedMin;
                maxSpawnPoint = correctedMax;
            }

            if (heatInfluenceRadius <= 0f)
            {
                Debug.LogWarning($"Invalid heat influence radius ({heatInfluenceRadius}). Must be greater than 0. Using default value of 5.");
                heatInfluenceRadius = 5f;
            }

            if (heatDecayRate <= 0f)
            {
                Debug.LogWarning($"Invalid heat decay rate ({heatDecayRate}). Must be greater than 0. Using default value of 0.5.");
                heatDecayRate = 0.5f;
            }
        }

        /// <summary>
        /// Initializes all game systems with their dependencies.
        /// </summary>
        private void InitializeSystems()
        {
            ValidateSpawnSettings();

            _spawnHeatMap = new SpawnHeatMap(
                minSpawnPoint,
                maxSpawnPoint,
                nodeSpacing,
                heatInfluenceRadius,
                heatDecayRate
            );

            if (_spawnHeatMap.GetNodeCount() == 0)
            {
                Debug.LogError("SpawnHeatMap failed to generate nodes. Check spawn boundaries and node spacing settings.");
            }

            _waveCalculator = new WaveCalculator(
                baseSpawnInterval,
                spawnIntervalScaling,
                baseEnemyCount,
                linearGrowthFactor,
                exponentialGrowthFactor
            );

            _enemySpawner = new EnemySpawner(
                _spawnHeatMap,
                potentialEnemies,
                enemiesParent
            );

            _waveManager = new WaveManager(_waveCalculator);
            _waveManager.OnWaveStarted += OnWaveStarted;
            _waveManager.OnWaveEnded += OnWaveEnded;

            _enemyTracker = new EnemyTracker();
        }

        /// <summary>
        /// Updates the main game loop, handling spawning and wave completion.
        /// </summary>
        private void UpdateGameLoop()
        {
            if (_waveManager.ShouldSpawnEnemy())
            {
                Enemy spawnedEnemy = _enemySpawner.SpawnEnemy();
                if (spawnedEnemy != null)
                {
                    _enemyTracker.AddEnemy(spawnedEnemy);
                }
            }

            if (_enemyTracker.IsWaveComplete(_waveManager.IsSpawning))
            {
                EndWave();
            }
        }

        /// <summary>
        /// Starts the game and begins the first wave.
        /// </summary>
        public void StartGame()
        {
            if (_gameStarted) return;

            GameStats.Reset();
            _gameStarted = true;
            _gameOver = false;
            _enemyTracker.Clear();
            _waveManager.Reset();
            _spawnHeatMap?.ResetHeat();

            StartWave();
        }

        /// <summary>
        /// Starts a new wave.
        /// </summary>
        private void StartWave()
        {
            if (GameStats.IsGameOver()) return;

            int currentWave = GameStats.GetCurrentWave();
            _waveManager.StartWave(currentWave);
        }

        /// <summary>
        /// Handles the wave started event.
        /// </summary>
        /// <param name="waveNumber">The wave number that started (1-indexed).</param>
        /// <param name="enemyCount">The number of enemies in this wave.</param>
        private void OnWaveStarted(int waveNumber, int enemyCount)
        {
            Debug.Log($"Wave {waveNumber} starting. Enemies to spawn: {enemyCount}");
        }

        /// <summary>
        /// Handles the wave ended event.
        /// </summary>
        /// <param name="waveNumber">The wave number that ended (1-indexed).</param>
        private void OnWaveEnded(int waveNumber)
        {
            Debug.Log($"Wave {waveNumber} complete!");
        }

        /// <summary>
        /// Ends the current wave and starts the next one after a delay.
        /// </summary>
        private void EndWave()
        {
            int currentWave = GameStats.GetCurrentWave();
            _waveManager.EndWave(currentWave);
            
            GameStats.NextWave();
            _spawnHeatMap.ResetHeat();
            
            StartCoroutine(WaitBetweenWaves());
        }

        /// <summary>
        /// Coroutine that waits between waves before starting the next one.
        /// </summary>
        private IEnumerator WaitBetweenWaves()
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            
            if (!GameStats.IsGameOver())
            {
                StartWave();
            }
        }

        /// <summary>
        /// Called when an enemy reaches the shore. Damages the town and removes the enemy.
        /// </summary>
        /// <param name="enemy">The enemy that reached the shore.</param>
        public void OnEnemyReachedShore(Enemy enemy)
        {
            if (enemy == null) return;

            GameStats.DamageTown(damagePerEnemy);
            _enemyTracker.RemoveEnemy(enemy);
            
            if (enemy.gameObject != null)
            {
                Destroy(enemy.gameObject);
            }

            Debug.Log($"Enemy reached shore! Town health: {GameStats.GetTownHealth()}/{GameStats.GetMaxTownHealth()}");
        }

        /// <summary>
        /// Called when an enemy dies. Removes the enemy from tracking.
        /// </summary>
        /// <param name="enemy">The enemy that died.</param>
        public void OnEnemyDied(Enemy enemy)
        {
            if (enemy == null) return;

            _enemyTracker.RemoveEnemy(enemy);
        }

        /// <summary>
        /// Handles the game over state.
        /// </summary>
        private void HandleGameOver()
        {
            if (_gameOver) return;

            _gameOver = true;
            _waveManager.Reset();
            Debug.Log($"Game Over! Waves survived: {GameStats.GetCurrentWave()}");
        }

        private void OnDestroy()
        {
            if (_waveManager != null)
            {
                _waveManager.OnWaveStarted -= OnWaveStarted;
                _waveManager.OnWaveEnded -= OnWaveEnded;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Vector3 center = (minSpawnPoint + maxSpawnPoint) / 2f;
            Vector3 size = maxSpawnPoint - minSpawnPoint;
            Gizmos.DrawWireCube(center, size);
        }
    }
}