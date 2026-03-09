using NUnit.Framework;
using UnityEngine;
using WildcardForest.Events;
using WildcardForest.Grid;
using WildcardForest.Hero;

namespace WildcardForest.Tests.EditMode
{
    /// <summary>
    /// Tests for HeroCombat damage dealing and tree felling logic.
    /// </summary>
    public class TreeCombatTests
    {
        private GameObject _heroGo;
        private HeroCombat _combat;
        private HeroConfig _config;
        private TreeData _treeData;
        private TreeFelledEvent _treeFelledEvent;

        [SetUp]
        public void SetUp()
        {
            _heroGo = new GameObject("TestHero");
            _combat = _heroGo.AddComponent<HeroCombat>();

            _config = ScriptableObject.CreateInstance<HeroConfig>();
            // BaseDamage defaults to 1

            _treeData = ScriptableObject.CreateInstance<TreeData>();
            // MaxHp defaults to 3, GoldValue defaults to 1
            // Use SerializedObject to set custom values
            var so = new UnityEditor.SerializedObject(_treeData);
            so.FindProperty("_maxHp").intValue = 3;
            so.FindProperty("_goldValue").intValue = 10;
            so.ApplyModifiedPropertiesWithoutUndo();

            _treeFelledEvent = ScriptableObject.CreateInstance<TreeFelledEvent>();

            _combat.SetConfig(_config);
            _combat.SetTreeFelledEvent(_treeFelledEvent);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_heroGo);
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_treeData);
            Object.DestroyImmediate(_treeFelledEvent);
        }

        [Test]
        public void PerformAttack_ReducesHpByBaseDamage()
        {
            _combat.SetTarget(_treeData);
            _combat.PerformAttack();
            Assert.AreEqual(2, _combat.CurrentTreeHp);
        }

        [Test]
        public void PerformAttack_ReturnsFalse_WhenTreeStillAlive()
        {
            _combat.SetTarget(_treeData);
            bool felled = _combat.PerformAttack();
            Assert.IsFalse(felled);
        }

        [Test]
        public void PerformAttack_ReturnsTrue_WhenTreeFelled()
        {
            _combat.SetTarget(_treeData);
            _combat.PerformAttack(); // HP: 3 -> 2
            _combat.PerformAttack(); // HP: 2 -> 1
            bool felled = _combat.PerformAttack(); // HP: 1 -> 0
            Assert.IsTrue(felled);
        }

        [Test]
        public void PerformAttack_ThreeAttacks_ReduceHpToZero()
        {
            _combat.SetTarget(_treeData);
            _combat.PerformAttack();
            _combat.PerformAttack();
            _combat.PerformAttack();
            Assert.AreEqual(0, _combat.CurrentTreeHp);
        }

        [Test]
        public void PerformAttack_FiresTreeFelledEvent_OnFell()
        {
            TreeFelledData received = default;
            bool eventFired = false;
            _treeFelledEvent.AddListener(data =>
            {
                eventFired = true;
                received = data;
            });

            _combat.SetTarget(_treeData);
            _combat.PerformAttack();
            _combat.PerformAttack();
            _combat.PerformAttack();

            Assert.IsTrue(eventFired, "TreeFelledEvent should fire when tree is felled");
            Assert.AreEqual(10, received.GoldValue);
        }

        [Test]
        public void HasTarget_ReturnsFalse_WhenNoTargetSet()
        {
            Assert.IsFalse(_combat.HasTarget);
        }

        [Test]
        public void HasTarget_ReturnsTrue_AfterSetTarget()
        {
            _combat.SetTarget(_treeData);
            Assert.IsTrue(_combat.HasTarget);
        }

        [Test]
        public void HasTarget_ReturnsFalse_AfterTreeFelled()
        {
            _combat.SetTarget(_treeData);
            _combat.PerformAttack();
            _combat.PerformAttack();
            _combat.PerformAttack();
            Assert.IsFalse(_combat.HasTarget);
        }

        [Test]
        public void SetTarget_InitializesHpFromTreeData()
        {
            _combat.SetTarget(_treeData);
            Assert.AreEqual(3, _combat.CurrentTreeHp);
        }
    }
}
