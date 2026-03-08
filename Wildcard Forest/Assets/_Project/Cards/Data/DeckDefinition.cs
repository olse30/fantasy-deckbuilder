using System.Collections.Generic;
using UnityEngine;

namespace WildcardForest.Cards
{
    /// <summary>
    /// Defines a deck as an ordered list of CardData references.
    /// Used for starter decks and future challenge/shop decks.
    /// </summary>
    [CreateAssetMenu(fileName = "NewDeck", menuName = "Wildcard Forest/Deck Definition")]
    public class DeckDefinition : ScriptableObject
    {
        [Tooltip("Cards included in this deck")]
        [SerializeField] private List<CardData> _cards = new();

        /// <summary>Read-only access to the cards in this deck.</summary>
        public IReadOnlyList<CardData> Cards => _cards;

        /// <summary>Number of cards in this deck.</summary>
        public int Count => _cards.Count;
    }
}
