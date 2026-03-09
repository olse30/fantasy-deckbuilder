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
    /// VP7: Hero attacks trees (visible delay at tree cells), trees fall.
    /// </summary>
    public class HeroCombatPlayTests
    {
        private GameObject _heroGo;
        private HeroController _hero;
        private HeroCombat _combat;
        private GridConfig _gridConfig;
        private HeroConfig _heroConfig;
        private TreeFelledEvent _treeFelledEvent;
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
            SetPrivateField(_heroConfig, "_baseDamage", 1);
            SetPrivateField(_heroConfig, "_walkSpeed", 100f); // Fast movement
            SetPrivateField(_heroConfig, "_attackInterval", 0.05f); // Fast attacks

            _treeFelledEvent = ScriptableObject.CreateInstance<TreeFelledEvent>();

            _treeData = ScriptableObject.CreateInstance<TreeData>();
            SetPrivateField(_treeData, "_treeName", "TestTree");
            SetPrivateField(_treeData, "_maxHp", 2);
            SetPrivateField(_treeData, "_goldValue", 5);
            SetPrivateField(_treeData, "_spawnWeight", 1f);

            _heroGo = new GameObject("TestHero");
            _heroGo.transform.position = new Vector3(0f, 1f, 0f);
            _hero = _heroGo.AddComponent<HeroController>();
            _combat = _heroGo.AddComponent<HeroCombat>();

            SetPrivateField(_hero, "_config", _heroConfig);
            SetPrivateField(_hero, "_gridConfig", _gridConfig);
            SetPrivateField(_combat, "_config", _heroConfig);
            SetPrivateField(_combat, "_treeFelledEvent", _treeFelledEvent);
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_heroGo);
            Object.Destroy(_gridConfig);
            Object.Destroy(_heroConfig);
            Object.Destroy(_treeFelledEvent);
            Object.Destroy(_treeData);
        }

        [UnityTest]
        public IEnumerator Hero_EntersAttackState_WhenReachingTreeCell()
        {
            // Every cell is a tree
            _hero.SetGridCallback((row, col) =>
                new CellData(CellContent.Tree, _treeData, null));

            _hero.StartMarching();

            // Wait for hero to reach first cell and enter attack state
            float timeout = 3f;
            float elapsed = 0f;
            while (_hero.CurrentState != HeroState.Attacking && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.AreEqual(HeroState.Attacking, _hero.CurrentState,
                "Hero should enter Attacking state upon reaching a tree cell");
        }

        [UnityTest]
        public IEnumerator Hero_FellsTree_AndFiresEvent()
        {
            bool treeFelled = false;
            int goldReceived = 0;
            _treeFelledEvent.AddListener(data =>
            {
                treeFelled = true;
                goldReceived = data.GoldValue;
            });

            // Every cell is a tree
            _hero.SetGridCallback((row, col) =>
                new CellData(CellContent.Tree, _treeData, null));

            _hero.StartMarching();

            // Wait for tree to be felled
            float timeout = 3f;
            float elapsed = 0f;
            while (!treeFelled && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(treeFelled, "A tree should have been felled");
            Assert.AreEqual(5, goldReceived, "Gold value should match tree data");
        }

        [UnityTest]
        public IEnumerator Hero_ResumesWalking_AfterFellingTree()
        {
            int stateChanges = 0;
            bool wasAttacking = false;
            bool resumedWalking = false;

            _hero.OnStateChanged += state =>
            {
                stateChanges++;
                if (state == HeroState.Attacking) wasAttacking = true;
                if (wasAttacking && state == HeroState.Walking) resumedWalking = true;
            };

            _hero.SetGridCallback((row, col) =>
                new CellData(CellContent.Tree, _treeData, null));

            _hero.StartMarching();

            float timeout = 3f;
            float elapsed = 0f;
            while (!resumedWalking && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.IsTrue(resumedWalking,
                "Hero should resume Walking after felling a tree");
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
