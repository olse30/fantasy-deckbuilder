using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WildcardForest.Economy;
using WildcardForest.Events;
using WildcardForest.Grid;
using WildcardForest.Hero;

namespace WildcardForest.Tests.PlayMode
{
    /// <summary>
    /// VP8: Gold counter updates when trees felled and chests collected.
    /// </summary>
    public class GoldEconomyPlayTests
    {
        private GameObject _heroGo;
        private GameObject _goldManagerGo;
        private HeroController _hero;
        private HeroCombat _combat;
        private GoldManager _goldManager;
        private GridConfig _gridConfig;
        private HeroConfig _heroConfig;
        private TreeFelledEvent _treeFelledEvent;
        private IntEvent _onGoldChanged;
        private TreeData _treeData;

        [SetUp]
        public void SetUp()
        {
            _gridConfig = ScriptableObject.CreateInstance<GridConfig>();
            SetPrivateField(_gridConfig, "_columnCount", 3);
            SetPrivateField(_gridConfig, "_cellSize", 2f);
            SetPrivateField(_gridConfig, "_rowsAhead", 5);
            SetPrivateField(_gridConfig, "_rowsBehind", 2);
            SetPrivateField(_gridConfig, "_lootFrequency", 0f);

            _heroConfig = ScriptableObject.CreateInstance<HeroConfig>();
            SetPrivateField(_heroConfig, "_baseDamage", 100); // One-shot
            SetPrivateField(_heroConfig, "_walkSpeed", 100f);
            SetPrivateField(_heroConfig, "_attackInterval", 0.01f);

            _treeFelledEvent = ScriptableObject.CreateInstance<TreeFelledEvent>();
            _onGoldChanged = ScriptableObject.CreateInstance<IntEvent>();

            _treeData = ScriptableObject.CreateInstance<TreeData>();
            SetPrivateField(_treeData, "_treeName", "TestTree");
            SetPrivateField(_treeData, "_maxHp", 1);
            SetPrivateField(_treeData, "_goldValue", 10);
            SetPrivateField(_treeData, "_spawnWeight", 1f);

            _heroGo = new GameObject("TestHero");
            _heroGo.transform.position = new Vector3(0f, 1f, 0f);
            _hero = _heroGo.AddComponent<HeroController>();
            _combat = _heroGo.AddComponent<HeroCombat>();

            SetPrivateField(_hero, "_config", _heroConfig);
            SetPrivateField(_hero, "_gridConfig", _gridConfig);
            SetPrivateField(_combat, "_config", _heroConfig);
            SetPrivateField(_combat, "_treeFelledEvent", _treeFelledEvent);

            _goldManagerGo = new GameObject("TestGoldManager");
            _goldManager = _goldManagerGo.AddComponent<GoldManager>();
            _goldManager.SetTreeFelledEvent(_treeFelledEvent);
            _goldManager.SetOnGoldChangedEvent(_onGoldChanged);
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_heroGo);
            Object.Destroy(_goldManagerGo);
            Object.Destroy(_gridConfig);
            Object.Destroy(_heroConfig);
            Object.Destroy(_treeFelledEvent);
            Object.Destroy(_onGoldChanged);
            Object.Destroy(_treeData);
        }

        [UnityTest]
        public IEnumerator GoldManager_ReceivesGold_WhenTreeFelled()
        {
            Assert.AreEqual(0, _goldManager.CurrentGold);

            _hero.SetGridCallback((row, col) =>
                new CellData(CellContent.Tree, _treeData, null));

            _hero.StartMarching();

            float timeout = 3f;
            float elapsed = 0f;
            while (_goldManager.CurrentGold == 0 && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.Greater(_goldManager.CurrentGold, 0,
                "GoldManager should have received gold from felled tree");
            Assert.AreEqual(10, _goldManager.CurrentGold,
                "Gold should match tree's goldValue");
        }

        [UnityTest]
        public IEnumerator GoldManager_AccumulatesGold_AcrossMultipleTrees()
        {
            _hero.SetGridCallback((row, col) =>
                new CellData(CellContent.Tree, _treeData, null));

            _hero.StartMarching();

            // Wait until at least 2 trees are felled
            float timeout = 5f;
            float elapsed = 0f;
            while (_goldManager.CurrentGold < 20 && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.GreaterOrEqual(_goldManager.CurrentGold, 20,
                "Gold should accumulate from multiple felled trees");
        }

        [UnityTest]
        public IEnumerator OnGoldChanged_FiresWithTotal_WhenTreeFelled()
        {
            int lastGoldTotal = -1;
            _onGoldChanged.AddListener(total => lastGoldTotal = total);

            _hero.SetGridCallback((row, col) =>
                new CellData(CellContent.Tree, _treeData, null));

            _hero.StartMarching();

            float timeout = 3f;
            float elapsed = 0f;
            while (lastGoldTotal < 0 && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(10, lastGoldTotal,
                "OnGoldChanged should fire with correct total");
        }

        private static void SetPrivateField(object obj, string fieldName, object value)
        {
            var field = obj.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            Assert.IsNotNull(field, $"Field '{fieldName}' not found on {obj.GetType().Name}");
            field.SetValue(obj, value);
        }
    }
}
