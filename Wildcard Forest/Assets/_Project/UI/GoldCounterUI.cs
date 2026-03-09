using UnityEngine;
using UnityEngine.UIElements;
using WildcardForest.Events;

namespace WildcardForest.UI
{
    /// <summary>
    /// Drives the gold counter HUD element using UI Toolkit.
    /// Listens to the OnGoldChanged IntEvent and updates the displayed gold total.
    /// </summary>
    public class GoldCounterUI : MonoBehaviour
    {
        [Tooltip("The UIDocument containing the gold counter layout")]
        [SerializeField] private UIDocument _uiDocument;

        [Tooltip("Event channel raised when the gold total changes")]
        [SerializeField] private IntEvent _onGoldChanged;

        private Label _goldLabel;

        private void OnEnable()
        {
            if (_uiDocument != null)
            {
                var root = _uiDocument.rootVisualElement;
                _goldLabel = root.Q<Label>("gold-value");
            }

            if (_goldLabel != null)
                _goldLabel.text = "0";

            if (_onGoldChanged != null)
                _onGoldChanged.AddListener(UpdateGold);
        }

        private void OnDisable()
        {
            if (_onGoldChanged != null)
                _onGoldChanged.RemoveListener(UpdateGold);
        }

        /// <summary>
        /// Updates the gold label text with the new total.
        /// </summary>
        /// <param name="total">The new gold total to display.</param>
        private void UpdateGold(int total)
        {
            if (_goldLabel != null)
                _goldLabel.text = total.ToString();
        }
    }
}
