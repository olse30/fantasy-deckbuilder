using System;
using UnityEngine;

namespace WildcardForest.Events
{
    /// <summary>
    /// Data payload for the tree-felled event, carrying the gold reward
    /// and world-space position of the felled tree.
    /// </summary>
    [Serializable]
    public struct TreeFelledData
    {
        /// <summary>Gold awarded for felling this tree.</summary>
        [Tooltip("Gold awarded for felling this tree")]
        public int GoldValue;

        /// <summary>World-space position where the tree was felled.</summary>
        [Tooltip("World-space position where the tree was felled")]
        public Vector3 Position;
    }

    /// <summary>
    /// Concrete event channel raised when a tree is felled.
    /// Carries <see cref="TreeFelledData"/> with gold value and position.
    /// Create assets via Assets > Create > Wildcard Forest > Events > Tree Felled Event.
    /// </summary>
    [CreateAssetMenu(fileName = "NewTreeFelledEvent", menuName = "Wildcard Forest/Events/Tree Felled Event")]
    public class TreeFelledEvent : GameEvent<TreeFelledData> { }
}
