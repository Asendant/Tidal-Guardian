using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Core.Game
{
    /// <summary>
    /// Manages a heat map based node graph for enemy spawning.
    /// Nodes with lower heat values are more likely to be selected for spawning.
    /// </summary>
    public class SpawnHeatMap
    {
        private List<SpawnNode> _nodes;
        private float _nodeSpacing;
        private float _heatInfluenceRadius;
        private float _heatDecayRate;

        /// <summary>
        /// Initializes a new instance of the SpawnHeatMap class.
        /// </summary>
        /// <param name="minSpawnPoint">The minimum spawn boundary (bottom-left).</param>
        /// <param name="maxSpawnPoint">The maximum spawn boundary (top-right).</param>
        /// <param name="nodeSpacing">The distance between nodes in the grid.</param>
        /// <param name="heatInfluenceRadius">The radius at which spawns affect nearby node heat.</param>
        /// <param name="heatDecayRate">The rate at which heat decays per second (heat units per second).</param>
        public SpawnHeatMap(Vector2 minSpawnPoint, Vector2 maxSpawnPoint, float nodeSpacing, float heatInfluenceRadius, float heatDecayRate = 0.5f)
        {
            _nodeSpacing = nodeSpacing;
            _heatInfluenceRadius = heatInfluenceRadius;
            _heatDecayRate = heatDecayRate;
            _nodes = new List<SpawnNode>();

            GenerateNodes(minSpawnPoint, maxSpawnPoint);
        }

        /// <summary>
        /// Generates the grid of spawn nodes within the specified boundaries.
        /// </summary>
        /// <param name="minSpawnPoint">The minimum spawn boundary.</param>
        /// <param name="maxSpawnPoint">The maximum spawn boundary.</param>
        private void GenerateNodes(Vector2 minSpawnPoint, Vector2 maxSpawnPoint)
        {
            _nodes.Clear();

            if (_nodeSpacing <= 0f)
            {
                Debug.LogError($"SpawnHeatMap: Invalid node spacing ({_nodeSpacing}). Must be greater than 0. Using default value of 1.");
                _nodeSpacing = 1f;
            }

            float width = maxSpawnPoint.x - minSpawnPoint.x;
            float height = maxSpawnPoint.y - minSpawnPoint.y;

            if (width <= 0f || height <= 0f)
            {
                Debug.LogError($"SpawnHeatMap: Invalid spawn boundaries. Min: {minSpawnPoint}, Max: {maxSpawnPoint}. Creating a single node at the center.");
                Vector2 center = (minSpawnPoint + maxSpawnPoint) / 2f;
                _nodes.Add(new SpawnNode(center));
                return;
            }

            int nodesX = Mathf.Max(1, Mathf.CeilToInt(width / _nodeSpacing));
            int nodesY = Mathf.Max(1, Mathf.CeilToInt(height / _nodeSpacing));

            for (int x = 0; x <= nodesX; x++)
            {
                for (int y = 0; y <= nodesY; y++)
                {
                    Vector2 position = new Vector2(
                        minSpawnPoint.x + (x * _nodeSpacing),
                        minSpawnPoint.y + (y * _nodeSpacing)
                    );

                    if (position.x <= maxSpawnPoint.x && position.y <= maxSpawnPoint.y)
                    {
                        _nodes.Add(new SpawnNode(position));
                    }
                }
            }

            if (_nodes.Count == 0)
            {
                Debug.LogWarning($"SpawnHeatMap: No nodes generated. Creating a single node at the center. Min: {minSpawnPoint}, Max: {maxSpawnPoint}, Spacing: {_nodeSpacing}");
                Vector2 center = (minSpawnPoint + maxSpawnPoint) / 2f;
                _nodes.Add(new SpawnNode(center));
            }
            else
            {
                Debug.Log($"SpawnHeatMap: Generated {_nodes.Count} nodes (Grid: {nodesX + 1}x{nodesY + 1})");
            }
        }

        /// <summary>
        /// Gets the number of nodes in the heat map.
        /// </summary>
        /// <returns>The number of nodes.</returns>
        public int GetNodeCount()
        {
            return _nodes.Count;
        }

        /// <summary>
        /// Selects a spawn position based on the heat map, preferring nodes with lower heat.
        /// </summary>
        /// <returns>The selected spawn position, or Vector2.zero if no valid node is found.</returns>
        public Vector2 SelectSpawnPosition()
        {
            if (_nodes.Count == 0)
            {
                Debug.LogError("SpawnHeatMap has no nodes! This should not happen. Check spawn boundaries and node spacing.");
                return Vector2.zero;
            }

            List<SpawnNode> validNodes = _nodes.Where(node => node.Heat < 1f).ToList();
            
            if (validNodes.Count == 0)
            {
                validNodes = _nodes;
            }

            float totalWeight = 0f;
            foreach (SpawnNode node in validNodes)
            {
                float weight = 1f - node.Heat;
                totalWeight += weight;
            }

            if (totalWeight <= 0f)
            {
                SpawnNode randomNode = validNodes[Random.Range(0, validNodes.Count)];
                return randomNode.Position;
            }

            float randomValue = Random.Range(0f, totalWeight);
            float currentWeight = 0f;

            foreach (SpawnNode node in validNodes)
            {
                currentWeight += (1f - node.Heat);
                if (randomValue <= currentWeight)
                {
                    return node.Position;
                }
            }

            return validNodes[validNodes.Count - 1].Position;
        }

        /// <summary>
        /// Increases heat at the specified position and nearby nodes based on distance.
        /// </summary>
        /// <param name="spawnPosition">The position where an enemy was spawned.</param>
        public void IncreaseHeatAtPosition(Vector2 spawnPosition)
        {
            SpawnNode closestNode = FindClosestNode(spawnPosition);
            if (closestNode == null) return;

            closestNode.SetHeat(1f);

            foreach (SpawnNode node in _nodes)
            {
                if (node == closestNode) continue;

                float distance = Vector2.Distance(node.Position, spawnPosition);
                if (distance <= _heatInfluenceRadius)
                {
                    float heatInfluence = 1f - (distance / _heatInfluenceRadius);
                    float newHeat = Mathf.Max(node.Heat, heatInfluence);
                    node.SetHeat(newHeat);
                }
            }
        }

        /// <summary>
        /// Finds the closest node to the specified position.
        /// </summary>
        /// <param name="position">The position to find the closest node for.</param>
        /// <returns>The closest SpawnNode, or null if no nodes exist.</returns>
        private SpawnNode FindClosestNode(Vector2 position)
        {
            if (_nodes.Count == 0) return null;

            SpawnNode closest = _nodes[0];
            float closestDistance = Vector2.Distance(closest.Position, position);

            foreach (SpawnNode node in _nodes)
            {
                float distance = Vector2.Distance(node.Position, position);
                if (distance < closestDistance)
                {
                    closest = node;
                    closestDistance = distance;
                }
            }

            return closest;
        }

        /// <summary>
        /// Decays heat for all nodes in the heat map over time.
        /// </summary>
        /// <param name="deltaTime">The time elapsed since the last frame.</param>
        public void DecayAllHeat(float deltaTime)
        {
            float decayAmount = _heatDecayRate * deltaTime;
            foreach (SpawnNode node in _nodes)
            {
                node.DecayHeat(decayAmount);
            }
        }

        /// <summary>
        /// Resets all heat values to zero.
        /// </summary>
        public void ResetHeat()
        {
            foreach (SpawnNode node in _nodes)
            {
                node.SetHeat(0f);
            }
        }
    }
}

