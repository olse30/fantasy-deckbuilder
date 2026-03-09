using UnityEngine;

namespace WildcardForest.Hero
{
    /// <summary>
    /// Configuration asset for hero stats and timing.
    /// Tunable values that control hero combat, movement, and attack cadence.
    /// </summary>
    [CreateAssetMenu(fileName = "HeroConfig", menuName = "Wildcard Forest/Hero Config")]
    public class HeroConfig : ScriptableObject
    {
        [Header("Combat")]
        [Tooltip("Damage dealt per attack swing")]
        [SerializeField] private int _baseDamage = 1;

        [Header("Movement")]
        [Tooltip("World units per second when walking between cells")]
        [SerializeField] private float _walkSpeed = 5f;

        [Header("Timing")]
        [Tooltip("Seconds between consecutive attack swings")]
        [SerializeField] private float _attackInterval = 0.5f;

        /// <summary>Damage dealt per attack swing.</summary>
        public int BaseDamage => _baseDamage;

        /// <summary>World units per second when walking between cells.</summary>
        public float WalkSpeed => _walkSpeed;

        /// <summary>Seconds between consecutive attack swings.</summary>
        public float AttackInterval => _attackInterval;
    }
}
