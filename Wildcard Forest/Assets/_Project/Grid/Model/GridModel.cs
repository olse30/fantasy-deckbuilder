using System;
using System.Collections.Generic;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Pure data model for the procedural forest grid.
    /// Manages rows of cells, supporting generation and recycling.
    /// No MonoBehaviour dependency -- fully unit-testable.
    /// </summary>
    public class GridModel
    {
        private readonly int _columnCount;
        private readonly List<CellData[]> _rows = new();

        /// <summary>Number of columns per row.</summary>
        public int ColumnCount => _columnCount;

        /// <summary>Number of active rows currently in the model.</summary>
        public int RowCount => _rows.Count;

        /// <summary>
        /// Creates a new grid model with the specified column count.
        /// </summary>
        /// <param name="columnCount">Number of columns per row.</param>
        public GridModel(int columnCount)
        {
            _columnCount = columnCount;
        }

        /// <summary>
        /// Generates a new row by calling the cell factory for each column index.
        /// The new row is appended to the internal row list.
        /// </summary>
        /// <param name="cellFactory">Factory function receiving column index, returning CellData.</param>
        /// <returns>The generated row as a CellData array.</returns>
        public CellData[] GenerateRow(Func<int, CellData> cellFactory)
        {
            var row = new CellData[_columnCount];
            for (int i = 0; i < _columnCount; i++)
                row[i] = cellFactory(i);

            _rows.Add(row);
            return row;
        }

        /// <summary>
        /// Removes the oldest (first) row from the model.
        /// Used to recycle rows that have scrolled behind the hero.
        /// </summary>
        public void RecycleOldestRow()
        {
            if (_rows.Count > 0)
                _rows.RemoveAt(0);
        }

        /// <summary>
        /// Returns the cell data at the specified row and column.
        /// </summary>
        /// <param name="row">Row index (0 = oldest active row).</param>
        /// <param name="col">Column index (0 = leftmost).</param>
        /// <returns>The CellData at the specified position.</returns>
        public CellData GetCell(int row, int col)
        {
            return _rows[row][col];
        }

        /// <summary>
        /// Returns the column traversal order for a given row index.
        /// Even rows traverse left-to-right (0,1,2,...), odd rows right-to-left (...,2,1,0).
        /// This creates the zig-zag pattern the hero follows.
        /// </summary>
        /// <param name="rowIndex">The row index to determine traversal direction.</param>
        /// <param name="columnCount">Number of columns in the row.</param>
        /// <returns>Array of column indices in traversal order.</returns>
        public static int[] GetTraversalOrder(int rowIndex, int columnCount)
        {
            var order = new int[columnCount];

            if (rowIndex % 2 == 0)
            {
                // Even rows: left to right
                for (int i = 0; i < columnCount; i++)
                    order[i] = i;
            }
            else
            {
                // Odd rows: right to left
                for (int i = 0; i < columnCount; i++)
                    order[i] = columnCount - 1 - i;
            }

            return order;
        }
    }
}
