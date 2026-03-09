using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Root component placed on each grid cell GameObject.
    /// Holds references to its child TreeView or LootView.
    /// </summary>
    public class CellView : MonoBehaviour
    {
        private CellData _data;
        private TreeView _treeView;
        private LootView _lootView;

        /// <summary>
        /// The cell data associated with this view.
        /// </summary>
        public CellData Data => _data;

        /// <summary>
        /// The tree view child component, if this is a tree cell.
        /// </summary>
        public TreeView TreeView => _treeView;

        /// <summary>
        /// The loot view child component, if this is a loot cell.
        /// </summary>
        public LootView LootView => _lootView;

        /// <summary>
        /// Initializes the cell view with data and activates the correct child view.
        /// </summary>
        /// <param name="data">The cell data for this cell.</param>
        /// <param name="treeView">The tree view child (may be null for loot cells).</param>
        /// <param name="lootView">The loot view child (may be null for tree cells).</param>
        public void Initialize(CellData data, TreeView treeView, LootView lootView)
        {
            _data = data;
            _treeView = treeView;
            _lootView = lootView;

            if (data.Type == CellContent.Tree && _treeView != null)
            {
                _treeView.gameObject.SetActive(true);
                _treeView.Initialize(data.TreeData);

                if (_lootView != null)
                    _lootView.gameObject.SetActive(false);
            }
            else if (data.Type == CellContent.Loot && _lootView != null)
            {
                _lootView.gameObject.SetActive(true);
                _lootView.Initialize(data.LootData);

                if (_treeView != null)
                    _treeView.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Resets the cell view state. Called by the pool on object acquisition.
        /// </summary>
        public void ResetView()
        {
            _data = default;

            if (_treeView != null)
            {
                _treeView.ResetView();
                _treeView.gameObject.SetActive(false);
            }

            if (_lootView != null)
            {
                _lootView.ResetView();
                _lootView.gameObject.SetActive(false);
            }
        }
    }
}
