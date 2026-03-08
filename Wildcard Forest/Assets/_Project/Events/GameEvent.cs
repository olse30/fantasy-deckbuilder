using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildcardForest.Events
{
    /// <summary>
    /// ScriptableObject-based void event channel. Systems subscribe via AddListener
    /// and respond when Raise is called. Decouples publishers from subscribers with
    /// zero direct references between systems.
    /// </summary>
    public class GameEvent : ScriptableObject
    {
        [Tooltip("Enable to log every Raise call to the console")]
        [SerializeField] private bool _debugLog;

        private readonly List<Action> _listeners = new();

        /// <summary>
        /// Broadcasts this event to all registered listeners.
        /// Iterates in reverse to safely handle listener removal during invocation.
        /// </summary>
        public void Raise()
        {
            if (_debugLog)
                UnityEngine.Debug.Log($"[Event] {name} raised ({_listeners.Count} listeners)");

            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i]?.Invoke();
        }

        /// <summary>Registers a listener to be invoked when this event is raised.</summary>
        /// <param name="listener">The callback to register.</param>
        public void AddListener(Action listener) => _listeners.Add(listener);

        /// <summary>Unregisters a listener so it no longer receives this event.</summary>
        /// <param name="listener">The callback to unregister.</param>
        public void RemoveListener(Action listener) => _listeners.Remove(listener);

        /// <summary>
        /// Removes all registered listeners. Call on scene load or domain reload
        /// to prevent stale references from destroyed objects.
        /// </summary>
        public void ClearListeners() => _listeners.Clear();
    }
}
