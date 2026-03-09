using NUnit.Framework;
using UnityEngine;
using WildcardForest.Grid;

namespace WildcardForest.Tests.EditMode
{
    [TestFixture]
    public class GridModelTests
    {
        private GridModel _model;
        private TreeData _treeData;
        private LootData _lootData;

        [SetUp]
        public void SetUp()
        {
            _model = new GridModel(5);
            _treeData = ScriptableObject.CreateInstance<TreeData>();
            _lootData = ScriptableObject.CreateInstance<LootData>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_treeData);
            Object.DestroyImmediate(_lootData);
        }

        [Test]
        public void Constructor_FiveColumns_StoresColumnCount()
        {
            Assert.AreEqual(5, _model.ColumnCount, "ColumnCount should match constructor argument");
        }

        [Test]
        public void GenerateRow_Default_CreatesRowWithCorrectColumnCount()
        {
            var row = _model.GenerateRow(col =>
                new CellData(CellContent.Tree, _treeData, null));

            Assert.AreEqual(5, row.Length, "Generated row should have 5 cells");
        }

        [Test]
        public void GenerateRow_Called_IncrementsRowCount()
        {
            Assert.AreEqual(0, _model.RowCount, "Initial RowCount should be 0");

            _model.GenerateRow(col => new CellData(CellContent.Tree, _treeData, null));
            Assert.AreEqual(1, _model.RowCount, "RowCount should be 1 after generating one row");

            _model.GenerateRow(col => new CellData(CellContent.Tree, _treeData, null));
            Assert.AreEqual(2, _model.RowCount, "RowCount should be 2 after generating two rows");
        }

        [Test]
        public void RecycleOldestRow_WithRows_DecrementsRowCount()
        {
            _model.GenerateRow(col => new CellData(CellContent.Tree, _treeData, null));
            _model.GenerateRow(col => new CellData(CellContent.Tree, _treeData, null));

            _model.RecycleOldestRow();
            Assert.AreEqual(1, _model.RowCount, "RowCount should be 1 after recycling one of two rows");
        }

        [Test]
        public void RecycleOldestRow_EmptyModel_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => _model.RecycleOldestRow(),
                "RecycleOldestRow on empty model should not throw");
        }

        [Test]
        public void GetCell_AfterGenerate_ReturnsCorrectData()
        {
            _model.GenerateRow(col =>
                col == 2
                    ? new CellData(CellContent.Loot, null, _lootData)
                    : new CellData(CellContent.Tree, _treeData, null));

            var treeCell = _model.GetCell(0, 0);
            Assert.AreEqual(CellContent.Tree, treeCell.Type, "Cell 0 should be a tree");
            Assert.AreEqual(_treeData, treeCell.TreeData, "Cell 0 should reference the tree data");

            var lootCell = _model.GetCell(0, 2);
            Assert.AreEqual(CellContent.Loot, lootCell.Type, "Cell 2 should be loot");
            Assert.AreEqual(_lootData, lootCell.LootData, "Cell 2 should reference the loot data");
        }

        [Test]
        public void GenerateRow_FactoryReceivesColumnIndex_IndicesAreCorrect()
        {
            int[] receivedIndices = new int[5];
            _model.GenerateRow(col =>
            {
                receivedIndices[col] = col;
                return new CellData(CellContent.Tree, _treeData, null);
            });

            for (int i = 0; i < 5; i++)
                Assert.AreEqual(i, receivedIndices[i],
                    $"Factory should receive column index {i}");
        }

        [Test]
        public void GetTraversalOrder_EvenRow_ReturnsLeftToRight()
        {
            var order = GridModel.GetTraversalOrder(0, 5);

            Assert.AreEqual(5, order.Length, "Traversal order should have 5 elements");
            Assert.AreEqual(new[] { 0, 1, 2, 3, 4 }, order,
                "Even row should traverse left to right");
        }

        [Test]
        public void GetTraversalOrder_OddRow_ReturnsRightToLeft()
        {
            var order = GridModel.GetTraversalOrder(1, 5);

            Assert.AreEqual(5, order.Length, "Traversal order should have 5 elements");
            Assert.AreEqual(new[] { 4, 3, 2, 1, 0 }, order,
                "Odd row should traverse right to left");
        }

        [Test]
        public void GetTraversalOrder_MultipleRows_AlternatesDirection()
        {
            var even = GridModel.GetTraversalOrder(2, 5);
            var odd = GridModel.GetTraversalOrder(3, 5);

            Assert.AreEqual(0, even[0], "Even row 2 should start at column 0");
            Assert.AreEqual(4, odd[0], "Odd row 3 should start at column 4");
        }

        [Test]
        public void RecycleOldestRow_RemovesFirstRow_SecondRowBecomesFirst()
        {
            _model.GenerateRow(col => new CellData(CellContent.Tree, _treeData, null));
            _model.GenerateRow(col => new CellData(CellContent.Loot, null, _lootData));

            _model.RecycleOldestRow();

            var cell = _model.GetCell(0, 0);
            Assert.AreEqual(CellContent.Loot, cell.Type,
                "After recycling first row, the loot row should be at index 0");
        }
    }
}
