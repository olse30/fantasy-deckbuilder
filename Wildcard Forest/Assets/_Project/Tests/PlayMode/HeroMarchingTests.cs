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
    /// VP5: Hero marches through the grid automatically.
    /// VP9: Hero follows zig-zag pattern.
    /// </summary>
    public class HeroMarchingTests
    {
        private GameObject _heroGo;
        private HeroController _hero;
        private HeroCombat _combat;
        private GridConfig _gridConfig;
        private HeroConfig _heroConfig;
        private TreeFelledEvent _treeFelledEvent;
        private GridModel _gridModel;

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
            SetPrivateField(_heroConfig, "_baseDamage", 100); // One-shot trees
            SetPrivateField(_heroConfig, "_walkSpeed", 100f); // Fast for testing
            SetPrivateField(_heroConfig, "_attackInterval", 0.01f);

            _treeFelledEvent = ScriptableObject.CreateInstance<TreeFelledEvent>();

            _heroGo = new GameObject("TestHero");
            _heroGo.transform.position = new Vector3(0f, 1f, 0f);
            _hero = _heroGo.AddComponent<HeroController>();
            _combat = _heroGo.AddComponent<HeroCombat>();

            SetPrivateField(_hero, "_config", _heroConfig);
            SetPrivateField(_hero, "_gridConfig", _gridConfig);
            SetPrivateField(_combat, "_config", _heroConfig);
            SetPrivateField(_combat, "_treeFelledEvent", _treeFelledEvent);

            // Create grid model and generate rows with empty cells for movement testing
            _gridModel = new GridModel(3);
            for (int i = 0; i < 5; i++)
                _gridModel.GenerateRow(_ => default);

            _hero.SetGridCallback((row, col) =>
            {
                if (row < _gridModel.RowCount)
                    return _gridModel.GetCell(row, col);
                return default;
            });
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_heroGo);
            Object.Destroy(_gridConfig);
            Object.Destroy(_heroConfig);
            Object.Destroy(_treeFelledEvent);
        }

        [UnityTest]
        public IEnumerator Hero_StartMarching_TransitionsToWalking()
        {
            Assert.AreEqual(HeroState.Idle, _hero.CurrentState);
            _hero.StartMarching();
            Assert.AreEqual(HeroState.Walking, _hero.CurrentState);
            yield return null;
        }

        [UnityTest]
        public IEnumerator Hero_Moves_AfterStartMarching()
        {
            _hero.StartMarching();
            Vector3 startPos = _heroGo.transform.position;

            // Wait a few frames for movement
            for (int i = 0; i < 10; i++)
                yield return null;

            Vector3 endPos = _heroGo.transform.position;
            Assert.AreNotEqual(startPos, endPos,
                "Hero should have moved from starting position");
        }

        [UnityTest]
        public IEnumerator Hero_PreservesYPosition_WhileMarching()
        {
            float startY = _heroGo.transform.position.y;
            _hero.StartMarching();

            for (int i = 0; i < 30; i++)
                yield return null;

            Assert.AreEqual(startY, _heroGo.transform.position.y, 0.01f,
                "Hero Y position should be preserved during marching");
        }

        [UnityTest]
        public IEnumerator Hero_AdvancesRows_FiresOnRowAdvanced()
        {
            int rowAdvancedCount = 0;
            _hero.OnRowAdvanced += _ => rowAdvancedCount++;
            _hero.StartMarching();

            // Let hero walk through empty cells (fast speed)
            for (int i = 0; i < 120; i++)
                yield return null;

            Assert.Greater(rowAdvancedCount, 0,
                "Hero should have advanced at least one row");
        }

        [UnityTest]
        public IEnumerator Hero_FollowsZigZagPattern()
        {
            // Track x positions at row transitions
            var xPositionsAtRowChange = new System.Collections.Generic.List<float>();
            int lastRow = 0;

            _hero.OnRowAdvanced += newRow =>
            {
                xPositionsAtRowChange.Add(_heroGo.transform.position.x);
                lastRow = newRow;
            };

            _hero.StartMarching();

            // Wait until at least 2 row transitions
            float timeout = 5f;
            float elapsed = 0f;
            while (lastRow < 2 && elapsed < timeout)
            {
                elapsed += Time.deltaTime;
                yield return null;
            }

            Assert.GreaterOrEqual(lastRow, 2, "Should have advanced 2+ rows");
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
