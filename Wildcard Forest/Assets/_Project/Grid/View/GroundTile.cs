using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Subtle ground variation for each grid cell.
    /// Randomly selects from a set of ground materials on spawn.
    /// </summary>
    public class GroundTile : MonoBehaviour
    {
        [Tooltip("Available ground material variants (grass, dirt, etc.)")]
        [SerializeField] private Material[] _groundMaterials;

        private Renderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
        }

        /// <summary>
        /// Picks a random material from the configured ground materials array
        /// and assigns it to this tile's renderer.
        /// </summary>
        public void Randomize()
        {
            if (_renderer == null || _groundMaterials == null || _groundMaterials.Length == 0)
                return;

            _renderer.sharedMaterial = _groundMaterials[Random.Range(0, _groundMaterials.Length)];
        }

        /// <summary>
        /// Resets the ground tile. No-op for ground tiles as they re-randomize on each spawn.
        /// </summary>
        public void Reset()
        {
            // No-op: ground tiles randomize on each spawn via Randomize()
        }
    }
}
