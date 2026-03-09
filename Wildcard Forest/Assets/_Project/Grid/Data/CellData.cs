namespace WildcardForest.Grid
{
    /// <summary>
    /// Immutable data describing the contents of a single grid cell.
    /// Each cell holds either a tree (with TreeData) or a loot pickup (with LootData).
    /// </summary>
    public readonly struct CellData
    {
        /// <summary>The type of content in this cell (Tree or Loot).</summary>
        public CellContent Type { get; }

        /// <summary>Tree data for this cell. Null when Type is Loot.</summary>
        public TreeData TreeData { get; }

        /// <summary>Loot data for this cell. Null when Type is Tree.</summary>
        public LootData LootData { get; }

        /// <summary>
        /// Creates a new CellData with the specified content type and data references.
        /// </summary>
        /// <param name="type">The type of content in this cell.</param>
        /// <param name="treeData">Tree data reference (null for loot cells).</param>
        /// <param name="lootData">Loot data reference (null for tree cells).</param>
        public CellData(CellContent type, TreeData treeData, LootData lootData)
        {
            Type = type;
            TreeData = treeData;
            LootData = lootData;
        }
    }
}
