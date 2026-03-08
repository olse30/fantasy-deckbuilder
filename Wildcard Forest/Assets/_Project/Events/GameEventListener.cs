using UnityEngine;
using UnityEngine.Events;

namespace WildcardForest.Events
{
    /// <summary>
    /// MonoBehaviour that subscribes to a void GameEvent channel via the inspector.
    /// Drag a GameEvent asset into the Event field and wire a UnityEvent response.
    /// Automatically subscribes on enable and unsubscribes on disable.
    /// </summary>
    public class GameEventListener : MonoBehaviour
    {
        [Tooltip("The event channel to listen to")]
        [SerializeField] private GameEvent _event;

        [Tooltip("Response invoked when the event is raised")]
        [SerializeField] private UnityEvent _response;

        /// <summary>Subscribes to the event channel when the component is enabled.</summary>
        private void OnEnable() => _event.AddListener(OnEventRaised);

        /// <summary>Unsubscribes from the event channel when the component is disabled.</summary>
        private void OnDisable() => _event.RemoveListener(OnEventRaised);

        private void OnEventRaised() => _response.Invoke();
    }
}
