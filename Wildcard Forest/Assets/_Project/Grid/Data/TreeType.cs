namespace WildcardForest.Grid
{
    /// <summary>
    /// Defines the available tree types in the forest grid.
    /// Each type has distinct HP and gold characteristics configured via TreeData SOs.
    /// </summary>
    public enum TreeType
    {
        /// <summary>Low HP, low gold yield. Most common tree.</summary>
        Sapling,

        /// <summary>Medium HP, medium gold yield.</summary>
        Oak,

        /// <summary>High HP, high gold yield. Rarest tree.</summary>
        Ancient
    }
}
