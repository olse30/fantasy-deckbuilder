namespace WildcardForest.Cards
{
    /// <summary>
    /// Defines how a card selects its target(s).
    /// Decoupled from CardType -- an Attack can target Area, a Buff can target Self.
    /// </summary>
    public enum TargetType
    {
        SingleTree,
        Area,
        Self,
        AllInRange
    }
}
