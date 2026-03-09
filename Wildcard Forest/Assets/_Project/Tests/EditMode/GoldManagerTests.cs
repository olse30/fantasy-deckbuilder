using NUnit.Framework;
using UnityEngine;
using WildcardForest.Economy;
using WildcardForest.Events;

namespace WildcardForest.Tests.EditMode
{
    /// <summary>
    /// Tests for GoldManager gold accumulation and event firing.
    /// </summary>
    public class GoldManagerTests
    {
        private GameObject _managerGo;
        private GoldManager _goldManager;
        private IntEvent _onGoldChanged;

        [SetUp]
        public void SetUp()
        {
            _managerGo = new GameObject("TestGoldManager");
            _goldManager = _managerGo.AddComponent<GoldManager>();

            _onGoldChanged = ScriptableObject.CreateInstance<IntEvent>();
            _goldManager.SetOnGoldChangedEvent(_onGoldChanged);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_managerGo);
            Object.DestroyImmediate(_onGoldChanged);
        }

        [Test]
        public void CurrentGold_StartsAtZero()
        {
            Assert.AreEqual(0, _goldManager.CurrentGold);
        }

        [Test]
        public void AddGold_IncreasesCurrentGold()
        {
            _goldManager.AddGold(5);
            Assert.AreEqual(5, _goldManager.CurrentGold);
        }

        [Test]
        public void AddGold_MultipleCallsAccumulate()
        {
            _goldManager.AddGold(3);
            _goldManager.AddGold(7);
            Assert.AreEqual(10, _goldManager.CurrentGold);
        }

        [Test]
        public void AddGold_FiresOnGoldChanged_WithCorrectTotal()
        {
            int receivedTotal = -1;
            _onGoldChanged.AddListener(total => receivedTotal = total);

            _goldManager.AddGold(5);
            Assert.AreEqual(5, receivedTotal);
        }

        [Test]
        public void AddGold_FiresOnGoldChanged_WithAccumulatedTotal()
        {
            int receivedTotal = -1;
            _onGoldChanged.AddListener(total => receivedTotal = total);

            _goldManager.AddGold(3);
            _goldManager.AddGold(7);
            Assert.AreEqual(10, receivedTotal);
        }

        [Test]
        public void AddLootGold_DelegatesToAddGold()
        {
            _goldManager.AddLootGold(12);
            Assert.AreEqual(12, _goldManager.CurrentGold);
        }

        [Test]
        public void AddLootGold_FiresOnGoldChanged()
        {
            int receivedTotal = -1;
            _onGoldChanged.AddListener(total => receivedTotal = total);

            _goldManager.AddLootGold(8);
            Assert.AreEqual(8, receivedTotal);
        }
    }
}
