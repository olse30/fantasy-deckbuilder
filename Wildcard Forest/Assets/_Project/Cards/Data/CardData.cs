using UnityEngine;

namespace WildcardForest.Cards
{
    /// <summary>
    /// Immutable card template stored as a Unity asset.
    /// All card information lives on this ScriptableObject -- one asset per card design.
    /// Use CardInstance to wrap this at runtime with a unique ID.
    /// </summary>
    [CreateAssetMenu(fileName = "NewCard", menuName = "Wildcard Forest/Card Data")]
    public class CardData : ScriptableObject
    {
        [Header("Identity")]
        [Tooltip("Display name shown on the card")]
        [SerializeField] private string _cardName;

        [Tooltip("Card description text")]
        [SerializeField, TextArea] private string _description;

        [Header("Classification")]
        [Tooltip("Functional category of the card")]
        [SerializeField] private CardType _cardType;

        [Tooltip("How the card selects its target(s)")]
        [SerializeField] private TargetType _targetType;

        [Tooltip("Rarity tier for shop/loot weighting")]
        [SerializeField] private CardRarity _rarity;

        [Header("Economy")]
        [Tooltip("Gold cost to purchase from shop")]
        [SerializeField] private int _goldCost;

        [Header("Effects")]
        [Tooltip("Damage dealt (Attack/AoE cards)")]
        [SerializeField] private int _damage;

        [Tooltip("Effect duration in seconds (Buff/Debuff cards)")]
        [SerializeField] private float _duration;

        [Tooltip("Area of effect radius (AoE/Area targeting)")]
        [SerializeField] private float _radius;

        [Tooltip("Number of targets affected")]
        [SerializeField] private int _targetCount = 1;

        [Tooltip("Multiplier applied to buffed stat")]
        [SerializeField] private float _buffMultiplier = 1f;

        [Header("Visuals")]
        [Tooltip("Small icon shown in hand and UI")]
        [SerializeField] private Sprite _icon;

        [Tooltip("Full card artwork")]
        [SerializeField] private Sprite _cardArt;

        [Tooltip("Tint color applied to card frame")]
        [SerializeField] private Color _tintColor = Color.white;

        /// <summary>Display name shown on the card.</summary>
        public string CardName => _cardName;

        /// <summary>Card description text.</summary>
        public string Description => _description;

        /// <summary>Functional category of the card.</summary>
        public CardType CardType => _cardType;

        /// <summary>How the card selects its target(s).</summary>
        public TargetType TargetType => _targetType;

        /// <summary>Rarity tier for shop/loot weighting.</summary>
        public CardRarity Rarity => _rarity;

        /// <summary>Gold cost to purchase from shop.</summary>
        public int GoldCost => _goldCost;

        /// <summary>Damage dealt (Attack/AoE cards).</summary>
        public int Damage => _damage;

        /// <summary>Effect duration in seconds (Buff/Debuff cards).</summary>
        public float Duration => _duration;

        /// <summary>Area of effect radius (AoE/Area targeting).</summary>
        public float Radius => _radius;

        /// <summary>Number of targets affected.</summary>
        public int TargetCount => _targetCount;

        /// <summary>Multiplier applied to buffed stat.</summary>
        public float BuffMultiplier => _buffMultiplier;

        /// <summary>Small icon shown in hand and UI.</summary>
        public Sprite Icon => _icon;

        /// <summary>Full card artwork.</summary>
        public Sprite CardArt => _cardArt;

        /// <summary>Tint color applied to card frame.</summary>
        public Color TintColor => _tintColor;
    }
}
