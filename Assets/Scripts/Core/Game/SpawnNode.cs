using UnityEngine;

namespace Core.Game
{
    /// <summary>
    /// Represents a single node in the spawn heat map grid.
    /// Each node tracks its position and current heat value.
    /// </summary>
    public class SpawnNode
    {
        private Vector2 _position;
        private float _heat;

        /// <summary>
        /// Gets the world position of this spawn node.
        /// </summary>
        public Vector2 Position => _position;

        /// <summary>
        /// Gets the current heat value of this node (0 = cold/preferred, 1 = hot/avoided).
        /// </summary>
        public float Heat => _heat;

        /// <summary>
        /// Initializes a new instance of the SpawnNode class.
        /// </summary>
        /// <param name="position">The world position of this node.</param>
        public SpawnNode(Vector2 position)
        {
            _position = position;
            _heat = 0f;
        }

        /// <summary>
        /// Sets the heat value for this node.
        /// </summary>
        /// <param name="heat">The heat value to set (clamped between 0 and 1).</param>
        public void SetHeat(float heat)
        {
            _heat = Mathf.Clamp01(heat);
        }

        /// <summary>
        /// Decays the heat value over time.
        /// </summary>
        /// <param name="decayRate">The rate at which heat decays (0-1).</param>
        public void DecayHeat(float decayRate)
        {
            _heat = Mathf.Max(0f, _heat - decayRate);
        }
    }
}

