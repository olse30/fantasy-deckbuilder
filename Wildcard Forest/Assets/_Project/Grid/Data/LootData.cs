using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Immutable loot template stored as a Unity asset.
    /// Defines a loot pickup type (e.g., gold chest) with configurable
    /// gold range, spawn weight, and prefab reference.
    /// </summary>
    [CreateAssetMenu(fileName = "NewLoot", menuName = "Wildcard Forest/Loot Data")]
    public class LootData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Display name for this loot type")]
        [SerializeField] private string _lootName;

        [Header("Rewards")]
        [Tooltip("Minimum gold awarded when collected")]
        [SerializeField] private int _goldMin = 5;

        [Tooltip("Maximum gold awarded when collected")]
        [SerializeField] private int _goldMax = 15;

        [Header("Spawning")]
        [Tooltip("Relative weight for weighted random selection")]
        [SerializeField] private float _spawnWeight = 1f;

        [Header("Visuals")]
        [Tooltip("Prefab instantiated in the grid cell")]
        [SerializeField] private GameObject _prefab;

        /// <summary>Display name for this loot type.</summary>
        public string LootName => _lootName;

        /// <summary>Minimum gold awarded when collected.</summary>
        public int GoldMin => _goldMin;

        /// <summary>Maximum gold awarded when collected.</summary>
        public int GoldMax => _goldMax;

        /// <summary>Relative weight for weighted random selection.</summary>
        public float SpawnWeight => _spawnWeight;

        /// <summary>Prefab instantiated in the grid cell.</summary>
        public GameObject Prefab => _prefab;

        /// <summary>
        /// Rolls a random gold amount within the configured [GoldMin, GoldMax] range (inclusive).
        /// </summary>
        /// <returns>A random gold value between GoldMin and GoldMax inclusive.</returns>
        public int RollGold()
        {
            return Random.Range(_goldMin, _goldMax + 1);
        }
    }
}
