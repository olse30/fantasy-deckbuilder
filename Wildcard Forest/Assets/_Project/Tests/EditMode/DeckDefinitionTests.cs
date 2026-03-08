using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using WildcardForest.Cards;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class DeckDefinitionTests
    {
        private DeckDefinition _deck;

        [SetUp]
        public void SetUp()
        {
            _deck = ScriptableObject.CreateInstance<DeckDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_deck);
        }

        [Test]
        public void Count_EmptyDeck_ReturnsZero()
        {
            Assert.AreEqual(0, _deck.Count, "Empty deck should have Count == 0");
        }

        [Test]
        public void Cards_EmptyDeck_ReturnsEmptyList()
        {
            Assert.IsNotNull(_deck.Cards, "Cards should not be null even when empty");
            Assert.AreEqual(0, _deck.Cards.Count,
                "Empty deck Cards list should have 0 elements");
        }

        [Test]
        public void Cards_PropertyType_IsIReadOnlyList()
        {
            Assert.IsInstanceOf<IReadOnlyList<CardData>>(_deck.Cards,
                "Cards property should be IReadOnlyList<CardData>");
        }
    }
}
