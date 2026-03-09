using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using WildcardForest.Core;
using WildcardForest.Events;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Manages the visual grid: spawns rows of ground tiles, trees, and loot using
    /// ObjectPool for efficient recycling. Exposes public methods for hero wiring
    /// without directly referencing the Hero assembly (avoids circular dependency).
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class GridManager : MonoBehaviour
    {
        [Header("Configuration")]
        [Tooltip("Grid configuration with dimensions and loot frequency")]
        [SerializeField] private GridConfig _gridConfig;

        [Tooltip("Available tree types for weighted random spawning")]
        [SerializeField] private TreeData[] _treeTypes;

        [Tooltip("Available loot types for spawning")]
        [SerializeField] private LootData[] _lootTypes;

        [Header("Prefabs")]
        [Tooltip("Ground tile prefab (scaled to cell size)")]
        [SerializeField] private GameObject _groundTilePrefab;

        [Tooltip("Tree prefabs corresponding to _treeTypes (indexed by order)")]
        [SerializeField] private GameObject[] _treePrefabs;

        [Tooltip("Loot chest prefab")]
        [SerializeField] private GameObject _lootPrefab;

        [Header("Events")]
        [Tooltip("Event channel raised when a tree is felled")]
        [SerializeField] private TreeFelledEvent _treeFelledEvent;

        private GridModel _gridModel;
        private ObjectPool<GameObject> _groundPool;
        private ObjectPool<GameObject>[] _treePools;
        private ObjectPool<GameObject> _lootPool;

        private readonly Dictionary<int, List<GameObject>> _activeRowObjects = new();
        private int _heroCurrentRow;
        private int _totalRowsGenerated;
        private int _oldestActiveRow;

        /// <summary>
        /// Callback to get cell data at a given (row, col). Suitable for passing
        /// to HeroController.SetGridCallback via external wiring.
        /// </summary>
        public Func<int, int, CellData> CellDataCallback => GetCellData;

        private void Awake()
        {
            // Filter out null entries from serialized arrays (can happen if SOs aren't assigned)
            _treeTypes = FilterNulls(_treeTypes);
            _lootTypes = FilterNulls(_lootTypes);
            _treePrefabs = FilterNulls(_treePrefabs);

            _gridModel = new GridModel(_gridConfig.ColumnCount);
            InitializePools();
        }

        private static T[] FilterNulls<T>(T[] array) where T : UnityEngine.Object
        {
            if (array == null) return System.Array.Empty<T>();
            var list = new List<T>();
            foreach (var item in array)
            {
                if (item != null) list.Add(item);
            }
            return list.ToArray();
        }

        private void Start()
        {
            // Generate initial rows
            for (int i = 0; i < _gridConfig.RowsAhead; i++)
            {
                GenerateNextRow();
            }
        }

        private void OnDestroy()
        {
            _groundPool?.Dispose();
            if (_treePools != null)
            {
                foreach (var pool in _treePools)
                    pool?.Dispose();
            }
            _lootPool?.Dispose();
        }

        /// <summary>
        /// Called when the hero advances to a new row. Generates new rows ahead
        /// and recycles rows that are too far behind. Wire this to
        /// HeroController.OnRowAdvanced via a bootstrap or editor script.
        /// </summary>
        /// <param name="newRow">The hero's new row index.</param>
        public void OnHeroAdvancedRow(int newRow)
        {
            _heroCurrentRow = newRow;

            // Generate rows ahead if needed
            while (_totalRowsGenerated < newRow + _gridConfig.RowsAhead)
            {
                GenerateNextRow();
            }

            // Recycle old rows
            var rowsToRemove = new List<int>();
            foreach (var kvp in _activeRowObjects)
            {
                if (kvp.Key < newRow - _gridConfig.RowsBehind)
                {
                    rowsToRemove.Add(kvp.Key);
                }
            }

            foreach (int row in rowsToRemove)
            {
                RecycleRow(row);
                _gridModel.RecycleOldestRow();
                _oldestActiveRow = row + 1;
            }
        }

        /// <summary>
        /// Returns the cell data at the specified grid position.
        /// Delegates to the underlying GridModel, adjusting for recycled rows.
        /// </summary>
        /// <param name="row">Absolute row index.</param>
        /// <param name="col">Column index.</param>
        /// <returns>The CellData at the given position.</returns>
        public CellData GetCellData(int row, int col)
        {
            int relativeRow = row - _oldestActiveRow;
            if (relativeRow >= 0 && relativeRow < _gridModel.RowCount)
                return _gridModel.GetCell(relativeRow, col);

            return default;
        }

        private void InitializePools()
        {
            const int defaultCapacity = 25;
            const int maxSize = 50;

            // Ground tile pool
            _groundPool = new ObjectPool<GameObject>(
                createFunc: () => Instantiate(_groundTilePrefab, transform),
                actionOnGet: go => { go.SetActive(true); },
                actionOnRelease: go => { go.SetActive(false); },
                actionOnDestroy: Destroy,
                collectionCheck: false,
                defaultCapacity: defaultCapacity,
                maxSize: maxSize
            );

            // Tree pools (one per tree type)
            if (_treePrefabs != null && _treePrefabs.Length > 0)
            {
                _treePools = new ObjectPool<GameObject>[_treePrefabs.Length];
                for (int i = 0; i < _treePrefabs.Length; i++)
                {
                    int index = i; // capture for closure
                    _treePools[i] = new ObjectPool<GameObject>(
                        createFunc: () => Instantiate(_treePrefabs[index], transform),
                        actionOnGet: go =>
                        {
                            go.SetActive(true);
                            var tv = go.GetComponent<TreeView>();
                            if (tv != null) tv.ResetView();
                        },
                        actionOnRelease: go => { go.SetActive(false); },
                        actionOnDestroy: Destroy,
                        collectionCheck: false,
                        defaultCapacity: defaultCapacity,
                        maxSize: maxSize
                    );
                }
            }
            else
            {
                _treePools = System.Array.Empty<ObjectPool<GameObject>>();
            }

            // Loot pool
            if (_lootPrefab != null)
            {
                _lootPool = new ObjectPool<GameObject>(
                    createFunc: () => Instantiate(_lootPrefab, transform),
                    actionOnGet: go =>
                    {
                        go.SetActive(true);
                        var lv = go.GetComponent<LootView>();
                        if (lv != null) lv.ResetView();
                    },
                    actionOnRelease: go => { go.SetActive(false); },
                    actionOnDestroy: Destroy,
                    collectionCheck: false,
                    defaultCapacity: 10,
                    maxSize: 20
                );
            }
        }

        private void GenerateNextRow()
        {
            int rowIndex = _totalRowsGenerated;
            CellData[] rowData = _gridModel.GenerateRow(CreateCellData);
            SpawnRow(rowIndex, rowData);
            _totalRowsGenerated++;
        }

        private CellData CreateCellData(int columnIndex)
        {
            if (_lootTypes != null && _lootTypes.Length > 0 &&
                UnityEngine.Random.value < _gridConfig.LootFrequency)
            {
                LootData loot = _lootTypes.Length == 1
                    ? _lootTypes[0]
                    : WeightedRandom.Select(_lootTypes, l => l.SpawnWeight);
                return new CellData(CellContent.Loot, null, loot);
            }

            if (_treeTypes != null && _treeTypes.Length > 0)
            {
                TreeData tree = _treeTypes.Length == 1
                    ? _treeTypes[0]
                    : WeightedRandom.Select(_treeTypes, t => t.SpawnWeight);
                return new CellData(CellContent.Tree, tree, null);
            }

            return default;
        }

        private void SpawnRow(int rowIndex, CellData[] rowData)
        {
            var rowObjects = new List<GameObject>();
            float cellSize = _gridConfig.CellSize;

            for (int col = 0; col < rowData.Length; col++)
            {
                Vector3 basePos = new Vector3(col * cellSize, 0f, rowIndex * cellSize);

                // Spawn ground tile
                if (_groundTilePrefab != null)
                {
                    GameObject ground = _groundPool.Get();
                    ground.transform.position = basePos;
                    var gt = ground.GetComponent<GroundTile>();
                    if (gt != null) gt.Randomize();
                    rowObjects.Add(ground);
                }

                // Spawn content (tree or chest)
                CellData cell = rowData[col];

                if (cell.Type == CellContent.Tree && cell.TreeData != null)
                {
                    int treeIndex = GetTreeTypeIndex(cell.TreeData);
                    if (treeIndex >= 0 && treeIndex < _treePools.Length)
                    {
                        GameObject treeGo = _treePools[treeIndex].Get();
                        treeGo.transform.position = basePos + new Vector3(0f, 0.5f, 0f);
                        var tv = treeGo.GetComponent<TreeView>();
                        if (tv != null)
                        {
                            tv.PoolIndex = treeIndex;
                            tv.Initialize(cell.TreeData);
                        }
                        rowObjects.Add(treeGo);
                    }
                }
                else if (cell.Type == CellContent.Loot && cell.LootData != null)
                {
                    if (_lootPool != null)
                    {
                        GameObject lootGo = _lootPool.Get();
                        lootGo.transform.position = basePos + new Vector3(0f, 0.5f, 0f);
                        var lv = lootGo.GetComponent<LootView>();
                        if (lv != null) lv.Initialize(cell.LootData);
                        rowObjects.Add(lootGo);
                    }
                }
            }

            _activeRowObjects[rowIndex] = rowObjects;
        }

        private int GetTreePoolIndex(GameObject go)
        {
            var tv = go.GetComponent<TreeView>();
            return tv != null ? tv.PoolIndex : 0;
        }

        private int GetTreeTypeIndex(TreeData treeData)
        {
            if (_treeTypes == null) return -1;
            for (int i = 0; i < _treeTypes.Length; i++)
            {
                if (_treeTypes[i] == treeData) return i;
            }
            return 0; // fallback to first tree type
        }

        private void RecycleRow(int rowIndex)
        {
            if (!_activeRowObjects.TryGetValue(rowIndex, out List<GameObject> objects))
                return;

            foreach (GameObject go in objects)
            {
                if (go == null) continue;

                // Determine which pool to return to
                var tv = go.GetComponent<TreeView>();
                if (tv != null)
                {
                    int poolIndex = GetTreePoolIndex(go);
                    if (poolIndex >= 0 && poolIndex < _treePools.Length)
                        _treePools[poolIndex].Release(go);
                    continue;
                }

                var lv = go.GetComponent<LootView>();
                if (lv != null)
                {
                    _lootPool?.Release(go);
                    continue;
                }

                var gt = go.GetComponent<GroundTile>();
                if (gt != null)
                {
                    _groundPool.Release(go);
                    continue;
                }

                // Unknown object - just deactivate
                go.SetActive(false);
            }

            _activeRowObjects.Remove(rowIndex);
        }
    }
}
