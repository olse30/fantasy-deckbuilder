using UnityEngine;
using WildcardForest.Events;
using WildcardForest.Grid;

namespace WildcardForest.Hero
{
    /// <summary>
    /// Handles hero damage dealing, attack timing, and tree HP tracking.
    /// Fires <see cref="TreeFelledEvent"/> when a tree's HP reaches zero.
    /// </summary>
    public class HeroCombat : MonoBehaviour
    {
        [Tooltip("Hero configuration with base damage and attack interval")]
        [SerializeField] private HeroConfig _config;

        [Tooltip("Event channel raised when a tree is felled")]
        [SerializeField] private TreeFelledEvent _treeFelledEvent;

        private int _currentTreeHp;
        private TreeData _currentTreeData;

        /// <summary>Current HP of the targeted tree. Zero if no target.</summary>
        public int CurrentTreeHp => _currentTreeHp;

        /// <summary>Whether the combat component currently has a tree target.</summary>
        public bool HasTarget => _currentTreeData != null;

        /// <summary>
        /// Sets the current tree target and initializes its HP from the tree data.
        /// </summary>
        /// <param name="treeData">The tree data defining max HP and gold value.</param>
        public void SetTarget(TreeData treeData)
        {
            _currentTreeData = treeData;
            _currentTreeHp = treeData.MaxHp;
        }

        /// <summary>
        /// Performs a single attack on the current target tree, reducing its HP
        /// by <see cref="HeroConfig.BaseDamage"/>. If HP reaches zero, fires
        /// <see cref="TreeFelledEvent"/> and clears the target.
        /// </summary>
        /// <returns>True if the tree was felled (HP reached 0), false otherwise.</returns>
        public bool PerformAttack()
        {
            if (_currentTreeData == null) return false;

            _currentTreeHp -= _config.BaseDamage;

            if (_currentTreeHp <= 0)
            {
                _currentTreeHp = 0;

                if (_treeFelledEvent != null)
                {
                    _treeFelledEvent.Raise(new TreeFelledData
                    {
                        GoldValue = _currentTreeData.GoldValue,
                        Position = transform.position
                    });
                }

                _currentTreeData = null;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Sets the hero config at runtime. Used for testing or late initialization.
        /// </summary>
        /// <param name="config">The hero configuration to use.</param>
        public void SetConfig(HeroConfig config)
        {
            _config = config;
        }

        /// <summary>
        /// Sets the tree felled event channel at runtime. Used for testing.
        /// </summary>
        /// <param name="treeFelledEvent">The event channel to raise on tree fell.</param>
        public void SetTreeFelledEvent(TreeFelledEvent treeFelledEvent)
        {
            _treeFelledEvent = treeFelledEvent;
        }
    }
}
