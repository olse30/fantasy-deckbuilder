namespace WildcardForest.Hero
{
    /// <summary>
    /// Possible states for the hero's state machine.
    /// Controls behavior during the auto-march loop.
    /// </summary>
    public enum HeroState
    {
        /// <summary>Hero is stationary, awaiting a command to begin marching.</summary>
        Idle,

        /// <summary>Hero is moving toward the next grid cell.</summary>
        Walking,

        /// <summary>Hero is attacking a tree in the current cell.</summary>
        Attacking,

        /// <summary>Hero is collecting loot from the current cell.</summary>
        Collecting
    }
}
