using NUnit.Framework;
using UnityEngine;
using WildcardForest.Grid;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class TreeDataTests
    {
        private TreeData _tree;

        [SetUp]
        public void SetUp()
        {
            _tree = ScriptableObject.CreateInstance<TreeData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_tree);
        }

        [Test]
        public void CreateInstance_Default_ReturnsNonNullScriptableObject()
        {
            Assert.IsNotNull(_tree, "CreateInstance<TreeData>() should return a non-null object");
        }

        [Test]
        public void MaxHp_Default_ReturnsThree()
        {
            Assert.AreEqual(3, _tree.MaxHp, "Default MaxHp should be 3");
        }

        [Test]
        public void GoldValue_Default_ReturnsOne()
        {
            Assert.AreEqual(1, _tree.GoldValue, "Default GoldValue should be 1");
        }

        [Test]
        public void SpawnWeight_Default_ReturnsOne()
        {
            Assert.AreEqual(1f, _tree.SpawnWeight, 0.001f, "Default SpawnWeight should be 1f");
        }

        [Test]
        public void TreeType_Default_ReturnsFirstEnumValue()
        {
            Assert.AreEqual(default(TreeType), _tree.TreeType,
                "Default TreeType should be the first enum value (Sapling)");
        }

        [Test]
        public void TreeName_Default_ReturnsNullOrEmpty()
        {
            Assert.IsTrue(string.IsNullOrEmpty(_tree.TreeName),
                "Default TreeName should be null or empty");
        }

        [Test]
        public void Prefab_Default_ReturnsNull()
        {
            Assert.IsNull(_tree.Prefab, "Default Prefab should be null");
        }

        [Test]
        public void Properties_BackingFields_AreAllPrivate()
        {
            var type = typeof(TreeData);
            var publicFields = type.GetFields(
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);

            Assert.AreEqual(0, publicFields.Length,
                "TreeData should have no public instance fields -- all backing fields must be private");
        }
    }
}
