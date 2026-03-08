namespace WildcardForest.Cards
{
    /// <summary>
    /// Runtime wrapper around CardData. Holds a read-only reference to the
    /// source asset plus a unique instance ID. No mutable state for Milestone 1.
    /// </summary>
    public class CardInstance
    {
        private static int _nextId;

        /// <summary>Unique identifier for this card instance.</summary>
        public int InstanceId { get; }

        /// <summary>Read-only reference to the source CardData asset.</summary>
        public CardData Data { get; }

        /// <summary>
        /// Creates a new card instance wrapping the given CardData with an auto-incrementing ID.
        /// </summary>
        /// <param name="data">The CardData asset this instance represents.</param>
        public CardInstance(CardData data)
        {
            Data = data;
            InstanceId = _nextId++;
        }
    }
}
