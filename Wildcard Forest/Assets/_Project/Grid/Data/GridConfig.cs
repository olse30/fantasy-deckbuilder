using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Configuration asset for the procedural forest grid.
    /// Controls grid dimensions, cell sizing, and loot distribution frequency.
    /// </summary>
    [CreateAssetMenu(fileName = "GridConfig", menuName = "Wildcard Forest/Grid Config")]
    public class GridConfig : ScriptableObject
    {
        [Header("Grid Dimensions")]
        [Tooltip("Number of columns in each row")]
        [SerializeField] private int _columnCount = 5;

        [Tooltip("World-space size of each cell")]
        [SerializeField] private float _cellSize = 2f;

        [Header("Row Management")]
        [Tooltip("Number of rows generated ahead of the hero")]
        [SerializeField] private int _rowsAhead = 10;

        [Tooltip("Number of rows kept behind the hero before recycling")]
        [SerializeField] private int _rowsBehind = 3;

        [Header("Loot Distribution")]
        [Tooltip("Probability that any given cell contains loot instead of a tree (~0.06 = ~1 chest per 2-3 rows in 5 cols)")]
        [SerializeField] private float _lootFrequency = 0.06f;

        /// <summary>Number of columns in each row.</summary>
        public int ColumnCount => _columnCount;

        /// <summary>World-space size of each cell.</summary>
        public float CellSize => _cellSize;

        /// <summary>Number of rows generated ahead of the hero.</summary>
        public int RowsAhead => _rowsAhead;

        /// <summary>Number of rows kept behind the hero before recycling.</summary>
        public int RowsBehind => _rowsBehind;

        /// <summary>Probability that any given cell contains loot instead of a tree.</summary>
        public float LootFrequency => _lootFrequency;
    }
}
