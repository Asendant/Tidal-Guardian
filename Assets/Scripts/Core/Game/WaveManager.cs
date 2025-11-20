using System;
using UnityEngine;

namespace Core.Game
{
    /// <summary>
    /// Manages wave state, progression, and spawning timing.
    /// </summary>
    public class WaveManager
    {
        private readonly WaveCalculator _waveCalculator;
        private int _enemiesSpawnedThisWave;
        private int _totalEnemiesToSpawn;
        private float _nextSpawnTime;
        private bool _isSpawning;

        /// <summary>
        /// Event raised when a wave starts.
        /// </summary>
        public event Action<int, int> OnWaveStarted;

        /// <summary>
        /// Event raised when a wave ends.
        /// </summary>
        public event Action<int> OnWaveEnded;

        /// <summary>
        /// Gets whether enemies are currently being spawned.
        /// </summary>
        public bool IsSpawning => _isSpawning;

        /// <summary>
        /// Gets the number of enemies spawned in the current wave.
        /// </summary>
        public int EnemiesSpawnedThisWave => _enemiesSpawnedThisWave;

        /// <summary>
        /// Gets the total number of enemies to spawn in the current wave.
        /// </summary>
        public int TotalEnemiesToSpawn => _totalEnemiesToSpawn;

        /// <summary>
        /// Initializes a new instance of the WaveManager class.
        /// </summary>
        /// <param name="waveCalculator">The calculator used for wave calculations.</param>
        public WaveManager(WaveCalculator waveCalculator)
        {
            _waveCalculator = waveCalculator;
        }

        /// <summary>
        /// Starts a new wave, calculating enemy count and resetting spawn state.
        /// </summary>
        /// <param name="waveNumber">The current wave number (0-indexed).</param>
        public void StartWave(int waveNumber)
        {
            _totalEnemiesToSpawn = _waveCalculator.CalculateEnemyCount(waveNumber);
            _enemiesSpawnedThisWave = 0;
            _isSpawning = true;
            _nextSpawnTime = Time.time;

            OnWaveStarted?.Invoke(waveNumber + 1, _totalEnemiesToSpawn);
        }

        /// <summary>
        /// Ends the current wave.
        /// </summary>
        /// <param name="waveNumber">The wave number that just ended (0-indexed).</param>
        public void EndWave(int waveNumber)
        {
            _isSpawning = false;
            OnWaveEnded?.Invoke(waveNumber + 1);
        }

        /// <summary>
        /// Checks if it's time to spawn the next enemy and updates spawn state.
        /// </summary>
        /// <returns>True if an enemy should be spawned, false otherwise.</returns>
        public bool ShouldSpawnEnemy()
        {
            if (!_isSpawning) return false;

            if (_enemiesSpawnedThisWave >= _totalEnemiesToSpawn)
            {
                _isSpawning = false;
                return false;
            }

            if (Time.time >= _nextSpawnTime)
            {
                _enemiesSpawnedThisWave++;
                
                if (_enemiesSpawnedThisWave < _totalEnemiesToSpawn)
                {
                    float interval = _waveCalculator.CalculateSpawnInterval(_enemiesSpawnedThisWave + 1);
                    _nextSpawnTime = Time.time + interval;
                }
                else
                {
                    _isSpawning = false;
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Resets the wave manager state.
        /// </summary>
        public void Reset()
        {
            _enemiesSpawnedThisWave = 0;
            _totalEnemiesToSpawn = 0;
            _isSpawning = false;
            _nextSpawnTime = 0f;
        }
    }
}

