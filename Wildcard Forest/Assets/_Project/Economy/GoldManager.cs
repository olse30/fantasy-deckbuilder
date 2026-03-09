using UnityEngine;
using WildcardForest.Events;

namespace WildcardForest.Economy
{
    /// <summary>
    /// Tracks the player's gold total and raises events on changes.
    /// Listens to <see cref="TreeFelledEvent"/> for automatic gold from felled trees.
    /// </summary>
    public class GoldManager : MonoBehaviour
    {
        [Tooltip("Event channel raised when a tree is felled (auto-adds gold)")]
        [SerializeField] private TreeFelledEvent _treeFelledEvent;

        [Tooltip("Event channel raised when gold total changes")]
        [SerializeField] private IntEvent _onGoldChanged;

        private int _currentGold;

        /// <summary>The player's current gold total.</summary>
        public int CurrentGold => _currentGold;

        /// <summary>
        /// Adds gold to the player's total and raises <see cref="IntEvent"/> with the new total.
        /// </summary>
        /// <param name="amount">Amount of gold to add.</param>
        public void AddGold(int amount)
        {
            _currentGold += amount;
            if (_onGoldChanged != null)
                _onGoldChanged.Raise(_currentGold);
        }

        /// <summary>
        /// Convenience method for adding gold from loot collection.
        /// Delegates to <see cref="AddGold"/>.
        /// </summary>
        /// <param name="amount">Amount of loot gold to add.</param>
        public void AddLootGold(int amount)
        {
            AddGold(amount);
        }

        /// <summary>
        /// Sets the OnGoldChanged event channel at runtime. Used for testing.
        /// </summary>
        /// <param name="onGoldChanged">The event channel to use.</param>
        public void SetOnGoldChangedEvent(IntEvent onGoldChanged)
        {
            _onGoldChanged = onGoldChanged;
        }

        /// <summary>
        /// Sets the TreeFelledEvent channel at runtime. Used for testing.
        /// </summary>
        /// <param name="treeFelledEvent">The event channel to listen to.</param>
        public void SetTreeFelledEvent(TreeFelledEvent treeFelledEvent)
        {
            _treeFelledEvent = treeFelledEvent;
        }

        private void OnEnable()
        {
            if (_treeFelledEvent != null)
                _treeFelledEvent.AddListener(OnTreeFelled);
        }

        private void OnDisable()
        {
            if (_treeFelledEvent != null)
                _treeFelledEvent.RemoveListener(OnTreeFelled);
        }

        private void OnTreeFelled(TreeFelledData data)
        {
            AddGold(data.GoldValue);
        }
    }
}
