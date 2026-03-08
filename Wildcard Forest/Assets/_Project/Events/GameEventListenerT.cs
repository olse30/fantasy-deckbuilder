using UnityEngine;
using UnityEngine.Events;

namespace WildcardForest.Events
{
    /// <summary>
    /// Generic typed MonoBehaviour listener for GameEvent&lt;T&gt; channels.
    /// Unity cannot serialize open generics in the inspector, so use concrete
    /// subclasses (e.g., IntEventListener) for inspector wiring.
    /// </summary>
    /// <typeparam name="T">The payload type matching the event channel.</typeparam>
    public class GameEventListener<T> : MonoBehaviour
    {
        [Tooltip("The typed event channel to listen to")]
        [SerializeField] private GameEvent<T> _event;

        [Tooltip("Response invoked with the event payload when raised")]
        [SerializeField] private UnityEvent<T> _response;

        /// <summary>Subscribes to the typed event channel when the component is enabled.</summary>
        private void OnEnable() => _event.AddListener(OnEventRaised);

        /// <summary>Unsubscribes from the typed event channel when the component is disabled.</summary>
        private void OnDisable() => _event.RemoveListener(OnEventRaised);

        private void OnEventRaised(T value) => _response.Invoke(value);
    }

    /// <summary>
    /// Concrete int-typed event listener for inspector use.
    /// Attach to a GameObject and wire an IntEvent channel in the inspector.
    /// </summary>
    public class IntEventListener : GameEventListener<int> { }
}
