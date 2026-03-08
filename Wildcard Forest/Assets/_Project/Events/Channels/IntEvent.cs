using UnityEngine;

namespace WildcardForest.Events
{
    /// <summary>
    /// Concrete int-typed event channel. Create assets via
    /// Assets > Create > Wildcard Forest > Events > Int Event.
    /// </summary>
    [CreateAssetMenu(fileName = "NewIntEvent", menuName = "Wildcard Forest/Events/Int Event")]
    public class IntEvent : GameEvent<int> { }
}
