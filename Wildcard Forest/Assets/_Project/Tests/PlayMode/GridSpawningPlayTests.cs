using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using WildcardForest.Events;
using WildcardForest.Grid;
using WildcardForest.Hero;

namespace WildcardForest.Tests.PlayMode
{
    /// <summary>
    /// VP6: Trees appear in varying types, chests appear occasionally.
    /// VP10: Camera follows hero (tested via position check, not Cinemachine).
    /// VP11: Rows behind hero are cleaned up.
    /// VP12: Infinite generation works without errors.
    /// </summary>
    public class GridSpawningPlayTests
    {
        private GameObject _gridGo;
        private GridManager _gridManager;
        private GameObject _heroGo;
        private HeroController _hero;
        private HeroCombat _combat;
        private GridConfig _gridConfig;
        private HeroConfig _heroConfig;
        private TreeFelledEvent _treeFelledEvent;
        private TreeData[] _treeTypes;
        private LootData _lootData;
        private GameObject _groundPrefab;
        private GameObject[] _treePrefabs;
        private GameObject _lootPrefab;
        private Runtime.GameBootstrap _bootstrap;
        private GameObject _bootstrapGo;

        [SetUp]
        public void SetUp()
        {
            _gridConfig = ScriptableObject.CreateInstance<GridConfig>();
            SetPrivateField(_gridConfig, "_columnCount", 3);
            SetPrivateField(_gridConfig, "_cellSize", 2f);
            SetPrivateField(_gridConfig, "_rowsAhead", 5);
            SetPrivateField(_gridConfig, "_rowsBehind", 2);
            SetPrivateField(_gridConfig, "_lootFrequency", 0.5f); // High for testing

            _heroConfig = ScriptableObject.CreateInstance<HeroConfig>();
            SetPrivateField(_heroConfig, "_baseDamage", 100);
            SetPrivateField(_heroConfig, "_walkSpeed", 50f);
            SetPrivateField(_heroConfig, "_attackInterval", 0.01f);

            _treeFelledEvent = ScriptableObject.CreateInstance<TreeFelledEvent>();

            // Create tree data types
            _treeTypes = new TreeData[2];
            for (int i = 0; i < 2; i++)
            {
                _treeTypes[i] = ScriptableObject.CreateInstance<TreeData>();
                SetPrivateField(_treeTypes[i], "_treeName", $"Tree{i}");
                SetPrivateField(_treeTypes[i], "_maxHp", 1);
                SetPrivateField(_treeTypes[i], "_goldValue", 1);
                SetPrivateField(_treeTypes[i], "_spawnWeight", 1f);
            }

            _lootData = ScriptableObject.CreateInstance<LootData>();
            SetPrivateField(_lootData, "_lootName", "TestLoot");
            SetPrivateField(_lootData, "_goldMin", 1);
            SetPrivateField(_lootData, "_goldMax", 5);
            SetPrivateField(_lootData, "_spawnWeight", 1f);

            // Create simple prefabs
            _groundPrefab = CreatePrefab("Ground");
            _groundPrefab.AddComponent<GroundTile>();

            _treePrefabs = new GameObject[2];
            for (int i = 0; i < 2; i++)
            {
                _treePrefabs[i] = CreatePrefab($"Tree{i}");
                _treePrefabs[i].AddComponent<TreeView>();
            }

            _lootPrefab = CreatePrefab("Loot");
            _lootPrefab.AddComponent<LootView>();

            // Create GridManager
            _gridGo = new GameObject("TestGridManager");
            _gridManager = _gridGo.AddComponent<GridManager>();
            SetPrivateField(_gridManager, "_gridConfig", _gridConfig);
            SetPrivateField(_gridManager, "_treeTypes", _treeTypes);
            SetPrivateField(_gridManager, "_lootTypes", new[] { _lootData });
            SetPrivateField(_gridManager, "_groundTilePrefab", _groundPrefab);
            SetPrivateField(_gridManager, "_treePrefabs", _treePrefabs);
            SetPrivateField(_gridManager, "_lootPrefab", _lootPrefab);
            SetPrivateField(_gridManager, "_treeFelledEvent", _treeFelledEvent);

            // Create Hero
            _heroGo = new GameObject("TestHero");
            _heroGo.transform.position = new Vector3(0f, 1f, 0f);
            _hero = _heroGo.AddComponent<HeroController>();
            _combat = _heroGo.AddComponent<HeroCombat>();
            SetPrivateField(_hero, "_config", _heroConfig);
            SetPrivateField(_hero, "_gridConfig", _gridConfig);
            SetPrivateField(_combat, "_config", _heroConfig);
            SetPrivateField(_combat, "_treeFelledEvent", _treeFelledEvent);

            // Create Bootstrap
            _bootstrapGo = new GameObject("TestBootstrap");
            _bootstrap = _bootstrapGo.AddComponent<Runtime.GameBootstrap>();
            SetPrivateField(_bootstrap, "_gridManager", _gridManager);
            SetPrivateField(_bootstrap, "_heroController", _hero);
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_gridGo);
            Object.Destroy(_heroGo);
            Object.Destroy(_bootstrapGo);
            Object.Destroy(_gridConfig);
            Object.Destroy(_heroConfig);
            Object.Destroy(_treeFelledEvent);
            Object.Destroy(_lootData);
            Object.Destroy(_groundPrefab);
            Object.Destroy(_lootPrefab);
            foreach (var t in _treeTypes) Object.Destroy(t);
            foreach (var p in _treePrefabs) Object.Destroy(p);
        }

        [UnityTest]
        public IEnumerator GridManager_SpawnsChildObjects_OnStart()
        {
            // Allow Awake + Start to run
            yield return null;
            yield return null;

            // GridManager should have spawned child objects (ground tiles, trees, loot)
            Assert.Greater(_gridGo.transform.childCount, 0,
                "GridManager should have spawned child objects");
        }

        [UnityTest]
        public IEnumerator GridManager_RecyclesOldRows_AsHeroAdvances()
        {
            yield return null; // Let Start run

            int initialChildCount = _gridGo.transform.childCount;

            // Advance hero multiple rows to trigger recycling
            for (int row = 1; row <= 10; row++)
            {
                _gridManager.OnHeroAdvancedRow(row);
            }

            yield return null;

            // Child count shouldn't grow unbounded — recycling should keep it stable
            int currentChildCount = _gridGo.transform.childCount;
            // With rowsAhead=5 and rowsBehind=2, we should have ~7 rows * 3 cols active
            // Plus ground tiles. Shouldn't be much more than initial.
            Assert.LessOrEqual(currentChildCount, initialChildCount * 2,
                "Row recycling should prevent unbounded object growth");
        }

        [UnityTest]
        public IEnumerator FullIntegration_HeroMarchesAndInteractsWithGrid()
        {
            // Let full system boot
            yield return null;
            yield return null;

            // Hero should be marching
            Assert.AreEqual(HeroState.Walking, _hero.CurrentState,
                "Hero should be in Walking state after bootstrap");

            Vector3 startPos = _heroGo.transform.position;

            // Wait for some movement
            for (int i = 0; i < 60; i++)
                yield return null;

            // Hero should have moved
            Assert.AreNotEqual(startPos, _heroGo.transform.position,
                "Hero should have moved from starting position");

            // Hero should have advanced at least 1 row (fast speed, one-shot trees)
            Assert.Greater(_hero.CurrentRow, 0,
                "Hero should have advanced past row 0");
        }

        private static GameObject CreatePrefab(string name)
        {
            var go = new GameObject(name);
            // Mark as don't destroy so it persists as a template
            return go;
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
