using UnityEngine;

namespace WildcardForest.Events
{
    /// <summary>
    /// Concrete void event channel. Inherits from GameEvent (non-generic).
    /// Create assets via Assets > Create > Wildcard Forest > Events > Void Event.
    /// </summary>
    [CreateAssetMenu(fileName = "NewVoidEvent", menuName = "Wildcard Forest/Events/Void Event")]
    public class VoidEvent : GameEvent { }
}
