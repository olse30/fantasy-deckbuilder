using System;
using System.Collections.Generic;
using UnityEngine;

namespace WildcardForest.Events
{
    /// <summary>
    /// Generic typed ScriptableObject event channel. Carries a payload of type T
    /// when raised. Unity cannot serialize open generic types, so concrete subclasses
    /// (e.g., IntEvent) must be created for inspector use.
    /// </summary>
    /// <typeparam name="T">The type of payload this event carries.</typeparam>
    public class GameEvent<T> : ScriptableObject
    {
        [Tooltip("Enable to log every Raise call to the console")]
        [SerializeField] private bool _debugLog;

        private readonly List<Action<T>> _listeners = new();

        /// <summary>
        /// Broadcasts this event with the given payload to all registered listeners.
        /// Iterates in reverse to safely handle listener removal during invocation.
        /// </summary>
        /// <param name="value">The payload to deliver to listeners.</param>
        public void Raise(T value)
        {
            if (_debugLog)
                UnityEngine.Debug.Log($"[Event] {name} raised with {value} ({_listeners.Count} listeners)");

            for (int i = _listeners.Count - 1; i >= 0; i--)
                _listeners[i]?.Invoke(value);
        }

        /// <summary>Registers a typed listener to be invoked when this event is raised.</summary>
        /// <param name="listener">The callback to register.</param>
        public void AddListener(Action<T> listener) => _listeners.Add(listener);

        /// <summary>Unregisters a typed listener so it no longer receives this event.</summary>
        /// <param name="listener">The callback to unregister.</param>
        public void RemoveListener(Action<T> listener) => _listeners.Remove(listener);

        /// <summary>
        /// Removes all registered listeners. Call on scene load or domain reload
        /// to prevent stale references from destroyed objects.
        /// </summary>
        public void ClearListeners() => _listeners.Clear();
    }
}
