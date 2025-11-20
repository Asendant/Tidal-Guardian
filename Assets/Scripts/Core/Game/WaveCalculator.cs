using UnityEngine;

namespace Core.Game
{
    /// <summary>
    /// Handles all wave-related calculations including enemy counts and spawn intervals.
    /// </summary>
    public class WaveCalculator
    {
        private readonly float _baseSpawnInterval;
        private readonly float _spawnIntervalScaling;
        private readonly int _baseEnemyCount;
        private readonly float _linearGrowthFactor;
        private readonly float _exponentialGrowthFactor;

        /// <summary>
        /// Initializes a new instance of the WaveCalculator class.
        /// </summary>
        /// <param name="baseSpawnInterval">The base time interval between enemy spawns.</param>
        /// <param name="spawnIntervalScaling">The scaling factor for spawn interval decay (0-1).</param>
        /// <param name="baseEnemyCount">The base number of enemies per wave.</param>
        /// <param name="linearGrowthFactor">The linear growth factor for enemy count.</param>
        /// <param name="exponentialGrowthFactor">The exponential growth factor for enemy count.</param>
        public WaveCalculator(float baseSpawnInterval, float spawnIntervalScaling, int baseEnemyCount, float linearGrowthFactor, float exponentialGrowthFactor)
        {
            _baseSpawnInterval = baseSpawnInterval;
            _spawnIntervalScaling = spawnIntervalScaling;
            _baseEnemyCount = baseEnemyCount;
            _linearGrowthFactor = linearGrowthFactor;
            _exponentialGrowthFactor = exponentialGrowthFactor;
        }

        /// <summary>
        /// Calculates the number of enemies to spawn for a given wave.
        /// Formula: E_n = e_0 + a*n + b*(n^1.3)
        /// </summary>
        /// <param name="waveNumber">The current wave number (0-indexed).</param>
        /// <returns>The number of enemies to spawn in this wave.</returns>
        public int CalculateEnemyCount(int waveNumber)
        {
            float n = waveNumber + 1;
            float enemyCount = _baseEnemyCount + (_linearGrowthFactor * n) + (_exponentialGrowthFactor * Mathf.Pow(n, 1.3f));
            return Mathf.Max(1, Mathf.RoundToInt(enemyCount));
        }

        /// <summary>
        /// Calculates the spawn interval for the nth enemy in the current wave.
        /// Formula: T_n = T_0 * (1 - s)^(n - 1)
        /// </summary>
        /// <param name="spawnNumber">The spawn number in the current wave (1-indexed).</param>
        /// <returns>The time interval until the next spawn.</returns>
        public float CalculateSpawnInterval(int spawnNumber)
        {
            return _baseSpawnInterval * Mathf.Pow(1f - _spawnIntervalScaling, spawnNumber - 1);
        }
    }
}

