using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Visual representation of a loot chest in the grid.
    /// Minimal for M1: shows the chest and hides it on collection.
    /// </summary>
    public class LootView : MonoBehaviour
    {
        private LootData _data;
        private MeshRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<MeshRenderer>();
        }

        /// <summary>
        /// Initializes the loot view with the given loot data.
        /// Ensures the visual is visible.
        /// </summary>
        /// <param name="data">The loot data defining this chest's properties.</param>
        public void Initialize(LootData data)
        {
            _data = data;
            if (_renderer != null)
                _renderer.enabled = true;
        }

        /// <summary>
        /// The loot data associated with this view.
        /// </summary>
        public LootData Data => _data;

        /// <summary>
        /// Collects the loot, hiding the chest visual.
        /// </summary>
        public void Collect()
        {
            if (_renderer != null)
                _renderer.enabled = false;
        }

        /// <summary>
        /// Resets the loot view to its initial visible state.
        /// Called by the object pool when re-acquiring this view.
        /// </summary>
        public void ResetView()
        {
            _data = null;
            if (_renderer != null)
                _renderer.enabled = true;
        }
    }
}
