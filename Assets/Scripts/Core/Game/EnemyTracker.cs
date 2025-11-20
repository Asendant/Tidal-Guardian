using System.Collections.Generic;
using System.Linq;
using Core.Enemies;

namespace Core.Game
{
    /// <summary>
    /// Tracks active enemies and determines wave completion status.
    /// </summary>
    public class EnemyTracker
    {
        private readonly List<Enemy> _activeEnemies;

        /// <summary>
        /// Initializes a new instance of the EnemyTracker class.
        /// </summary>
        public EnemyTracker()
        {
            _activeEnemies = new List<Enemy>();
        }

        /// <summary>
        /// Gets the number of currently active enemies.
        /// </summary>
        public int ActiveEnemyCount => _activeEnemies.Count;

        /// <summary>
        /// Adds an enemy to the tracking list.
        /// </summary>
        /// <param name="enemy">The enemy to track.</param>
        public void AddEnemy(Enemy enemy)
        {
            if (enemy != null && !_activeEnemies.Contains(enemy))
            {
                _activeEnemies.Add(enemy);
            }
        }

        /// <summary>
        /// Removes an enemy from the tracking list.
        /// </summary>
        /// <param name="enemy">The enemy to stop tracking.</param>
        public void RemoveEnemy(Enemy enemy)
        {
            if (enemy != null)
            {
                _activeEnemies.Remove(enemy);
            }
        }

        /// <summary>
        /// Cleans up null references from the tracking list.
        /// </summary>
        public void CleanupNullEnemies()
        {
            _activeEnemies.RemoveAll(enemy => enemy == null);
        }

        /// <summary>
        /// Checks if all enemies have been cleared (wave is complete).
        /// </summary>
        /// <param name="isSpawning">Whether enemies are currently being spawned.</param>
        /// <returns>True if the wave is complete, false otherwise.</returns>
        public bool IsWaveComplete(bool isSpawning)
        {
            CleanupNullEnemies();
            return _activeEnemies.Count == 0 && !isSpawning;
        }

        /// <summary>
        /// Clears all tracked enemies.
        /// </summary>
        public void Clear()
        {
            _activeEnemies.Clear();
        }
    }
}

