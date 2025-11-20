namespace Core.Game
{
    /// <summary>
    /// Manages global game statistics and state.
    /// </summary>
    public static class GameStats
    {
        private static int _currentWave = 0;
        private static int _maxTownHealth = 100;
        private static int _townHealth = 100;

        /// <summary>
        /// Gets the current wave number.
        /// </summary>
        /// <returns>The current wave number.</returns>
        public static int GetCurrentWave()
        {
            return _currentWave;
        }

        /// <summary>
        /// Gets the maximum town health.
        /// </summary>
        /// <returns>The maximum town health value.</returns>
        public static int GetMaxTownHealth()
        {
            return _maxTownHealth;
        }

        /// <summary>
        /// Gets the current town health.
        /// </summary>
        /// <returns>The current town health value.</returns>
        public static int GetTownHealth()
        {
            return _townHealth;
        }

        /// <summary>
        /// Damages the town by the specified amount.
        /// </summary>
        /// <param name="damage">The amount of damage to apply.</param>
        public static void DamageTown(int damage)
        {
            _townHealth = UnityEngine.Mathf.Max(0, _townHealth - damage);
        }

        /// <summary>
        /// Heals the town by the specified amount.
        /// </summary>
        /// <param name="heal">The amount of health to restore.</param>
        public static void HealTown(int heal)
        {
            _townHealth = UnityEngine.Mathf.Min(_maxTownHealth, _townHealth + heal);
        }

        /// <summary>
        /// Advances to the next wave.
        /// </summary>
        public static void NextWave()
        {
            _currentWave++;
        }

        /// <summary>
        /// Resets all game statistics to their initial values.
        /// </summary>
        public static void Reset()
        {
            _currentWave = 0;
            _townHealth = _maxTownHealth;
        }

        /// <summary>
        /// Checks if the game is over (town health is zero).
        /// </summary>
        /// <returns>True if the game is over, false otherwise.</returns>
        public static bool IsGameOver()
        {
            return _townHealth <= 0;
        }
    }
}