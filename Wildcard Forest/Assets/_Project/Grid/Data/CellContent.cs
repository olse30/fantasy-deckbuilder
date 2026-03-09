namespace WildcardForest.Grid
{
    /// <summary>
    /// Identifies what type of content occupies a grid cell.
    /// Every cell contains either a tree or a loot pickup -- no empty cells.
    /// </summary>
    public enum CellContent
    {
        /// <summary>Cell contains a tree that must be felled.</summary>
        Tree,

        /// <summary>Cell contains a loot pickup (e.g., gold chest).</summary>
        Loot
    }
}
