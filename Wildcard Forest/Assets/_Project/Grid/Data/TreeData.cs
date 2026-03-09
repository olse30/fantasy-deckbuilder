using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Immutable tree template stored as a Unity asset.
    /// One ScriptableObject per tree type (Sapling, Oak, Ancient) with
    /// HP, gold value, spawn weight, and prefab reference.
    /// </summary>
    [CreateAssetMenu(fileName = "NewTree", menuName = "Wildcard Forest/Tree Data")]
    public class TreeData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Display name for this tree type")]
        [SerializeField] private string _treeName;

        [Tooltip("Classification of this tree")]
        [SerializeField] private TreeType _treeType;

        [Header("Stats")]
        [Tooltip("Hit points before the tree is felled")]
        [SerializeField] private int _maxHp = 3;

        [Tooltip("Gold awarded when this tree is felled")]
        [SerializeField] private int _goldValue = 1;

        [Header("Spawning")]
        [Tooltip("Relative weight for weighted random selection (higher = more common)")]
        [SerializeField] private float _spawnWeight = 1f;

        [Header("Visuals")]
        [Tooltip("Prefab instantiated in the grid cell")]
        [SerializeField] private GameObject _prefab;

        /// <summary>Display name for this tree type.</summary>
        public string TreeName => _treeName;

        /// <summary>Classification of this tree.</summary>
        public TreeType TreeType => _treeType;

        /// <summary>Hit points before the tree is felled.</summary>
        public int MaxHp => _maxHp;

        /// <summary>Gold awarded when this tree is felled.</summary>
        public int GoldValue => _goldValue;

        /// <summary>Relative weight for weighted random selection.</summary>
        public float SpawnWeight => _spawnWeight;

        /// <summary>Prefab instantiated in the grid cell.</summary>
        public GameObject Prefab => _prefab;
    }
}
