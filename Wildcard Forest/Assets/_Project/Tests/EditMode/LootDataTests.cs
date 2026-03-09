using NUnit.Framework;
using UnityEngine;
using WildcardForest.Grid;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class LootDataTests
    {
        private LootData _loot;

        [SetUp]
        public void SetUp()
        {
            _loot = ScriptableObject.CreateInstance<LootData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_loot);
        }

        [Test]
        public void CreateInstance_Default_ReturnsNonNullScriptableObject()
        {
            Assert.IsNotNull(_loot, "CreateInstance<LootData>() should return a non-null object");
        }

        [Test]
        public void GoldMin_Default_ReturnsFive()
        {
            Assert.AreEqual(5, _loot.GoldMin, "Default GoldMin should be 5");
        }

        [Test]
        public void GoldMax_Default_ReturnsFifteen()
        {
            Assert.AreEqual(15, _loot.GoldMax, "Default GoldMax should be 15");
        }

        [Test]
        public void SpawnWeight_Default_ReturnsOne()
        {
            Assert.AreEqual(1f, _loot.SpawnWeight, 0.001f, "Default SpawnWeight should be 1f");
        }

        [Test]
        public void LootName_Default_ReturnsNullOrEmpty()
        {
            Assert.IsTrue(string.IsNullOrEmpty(_loot.LootName),
                "Default LootName should be null or empty");
        }

        [Test]
        public void Prefab_Default_ReturnsNull()
        {
            Assert.IsNull(_loot.Prefab, "Default Prefab should be null");
        }

        [Test]
        public void RollGold_Over1000Rolls_AlwaysWithinRange()
        {
            for (int i = 0; i < 1000; i++)
            {
                int gold = _loot.RollGold();
                Assert.GreaterOrEqual(gold, _loot.GoldMin,
                    $"RollGold() returned {gold} which is below GoldMin ({_loot.GoldMin})");
                Assert.LessOrEqual(gold, _loot.GoldMax,
                    $"RollGold() returned {gold} which is above GoldMax ({_loot.GoldMax})");
            }
        }

        [Test]
        public void Properties_BackingFields_AreAllPrivate()
        {
            var type = typeof(LootData);
            var publicFields = type.GetFields(
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);

            Assert.AreEqual(0, publicFields.Length,
                "LootData should have no public instance fields -- all backing fields must be private");
        }
    }
}
