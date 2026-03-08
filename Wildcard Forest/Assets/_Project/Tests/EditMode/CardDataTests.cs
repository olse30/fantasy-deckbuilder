using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using WildcardForest.Cards;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class CardDataTests
    {
        private CardData _card;

        [SetUp]
        public void SetUp()
        {
            _card = ScriptableObject.CreateInstance<CardData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_card);
        }

        [Test]
        public void CreateInstance_Default_ReturnsNonNullScriptableObject()
        {
            Assert.IsNotNull(_card, "CreateInstance<CardData>() should return a non-null object");
        }

        [Test]
        public void Damage_Default_ReturnsZero()
        {
            Assert.AreEqual(0, _card.Damage, "Default Damage should be 0");
        }

        [Test]
        public void TargetCount_Default_ReturnsOne()
        {
            Assert.AreEqual(1, _card.TargetCount, "Default TargetCount should be 1");
        }

        [Test]
        public void BuffMultiplier_Default_ReturnsOne()
        {
            Assert.AreEqual(1f, _card.BuffMultiplier, 0.001f,
                "Default BuffMultiplier should be 1f");
        }

        [Test]
        public void TintColor_Default_ReturnsWhite()
        {
            Assert.AreEqual(Color.white, _card.TintColor,
                "Default TintColor should be Color.white");
        }

        [Test]
        public void GoldCost_Default_ReturnsZero()
        {
            Assert.AreEqual(0, _card.GoldCost, "Default GoldCost should be 0");
        }

        [Test]
        public void Duration_Default_ReturnsZero()
        {
            Assert.AreEqual(0f, _card.Duration, 0.001f, "Default Duration should be 0");
        }

        [Test]
        public void Radius_Default_ReturnsZero()
        {
            Assert.AreEqual(0f, _card.Radius, 0.001f, "Default Radius should be 0");
        }

        [Test]
        public void CardType_Default_ReturnsFirstEnumValue()
        {
            Assert.AreEqual(default(CardType), _card.CardType,
                "Default CardType should be the first enum value");
        }

        [Test]
        public void TargetType_Default_ReturnsFirstEnumValue()
        {
            Assert.AreEqual(default(TargetType), _card.TargetType,
                "Default TargetType should be the first enum value");
        }

        [Test]
        public void Rarity_Default_ReturnsFirstEnumValue()
        {
            Assert.AreEqual(default(CardRarity), _card.Rarity,
                "Default Rarity should be the first enum value");
        }

        [Test]
        public void Properties_BackingFields_AreAllPrivate()
        {
            var type = typeof(CardData);
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
            var publicFields = type.GetFields(BindingFlags.Instance | BindingFlags.Public);

            Assert.AreEqual(0, publicFields.Length,
                "CardData should have no public instance fields -- all backing fields must be private");
            Assert.Greater(fields.Length, 0,
                "CardData should have private backing fields for its properties");
        }

        [Test]
        public void CardName_Default_ReturnsNullOrEmpty()
        {
            Assert.IsTrue(string.IsNullOrEmpty(_card.CardName),
                "Default CardName should be null or empty");
        }

        [Test]
        public void Description_Default_ReturnsNullOrEmpty()
        {
            Assert.IsTrue(string.IsNullOrEmpty(_card.Description),
                "Default Description should be null or empty");
        }

        [Test]
        public void Icon_Default_ReturnsNull()
        {
            Assert.IsNull(_card.Icon, "Default Icon should be null");
        }

        [Test]
        public void CardArt_Default_ReturnsNull()
        {
            Assert.IsNull(_card.CardArt, "Default CardArt should be null");
        }
    }
}
