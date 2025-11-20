using UnityEngine;

namespace Core.Enemies
{
    /// <summary>
    /// Base class for all enemy entities in the game.
    /// Handles enemy lifecycle events and notifications to the game manager.
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        private bool _hasReachedShore;
        private bool _isDead;

        /// <summary>
        /// Gets whether this enemy has reached the shore.
        /// </summary>
        public bool HasReachedShore => _hasReachedShore;

        /// <summary>
        /// Gets whether this enemy is dead.
        /// </summary>
        public bool IsDead => _isDead;

        /// <summary>
        /// Called when the enemy reaches the shore. Notifies the game manager.
        /// </summary>
        public void OnReachShore()
        {
            if (_hasReachedShore || _isDead) return;

            _hasReachedShore = true;
            Core.Game.GameManager.Instance?.OnEnemyReachedShore(this);
        }

        /// <summary>
        /// Called when the enemy dies. Notifies the game manager.
        /// </summary>
        public void OnDeath()
        {
            if (_isDead) return;

            _isDead = true;
            Core.Game.GameManager.Instance?.OnEnemyDied(this);
        }
    }
}