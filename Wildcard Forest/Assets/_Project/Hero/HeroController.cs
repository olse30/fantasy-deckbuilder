using System;
using UnityEngine;
using WildcardForest.Grid;

namespace WildcardForest.Hero
{
    /// <summary>
    /// Master state machine that drives the hero's auto-march behavior.
    /// Manages transitions between Idle, Walking, Attacking, and Collecting states.
    /// </summary>
    public class HeroController : MonoBehaviour
    {
        [Tooltip("Hero configuration with movement speed and timing")]
        [SerializeField] private HeroConfig _config;

        [Tooltip("Grid configuration for cell size and column count")]
        [SerializeField] private GridConfig _gridConfig;

        private HeroState _currentState = HeroState.Idle;
        private int _currentRow;
        private int _currentColIndex;
        private int[] _traversalOrder;
        private Vector3 _moveTarget;
        private bool _isMoving;
        private float _attackTimer;

        private HeroCombat _combat;
        private Func<int, int, CellData> _getCellData;

        /// <summary>The hero's current state in the state machine.</summary>
        public HeroState CurrentState => _currentState;

        /// <summary>Fired when the hero transitions to a new state.</summary>
        public event Action<HeroState> OnStateChanged;

        /// <summary>Fired when the hero advances to a new row, carrying the new row index.</summary>
        public event Action<int> OnRowAdvanced;

        /// <summary>The hero's current row index in the grid.</summary>
        public int CurrentRow => _currentRow;

        private void Awake()
        {
            _combat = GetComponent<HeroCombat>();
        }

        /// <summary>
        /// Injects config references at runtime, making the hero independent of
        /// fragile prefab-instance serialized overrides.
        /// </summary>
        public void Initialize(HeroConfig heroConfig, GridConfig gridConfig)
        {
            _config = heroConfig;
            _gridConfig = gridConfig;
        }

        /// <summary>
        /// Provides a cell data lookup function, decoupling the hero from GridManager.
        /// </summary>
        /// <param name="getCellData">Function taking (row, col) and returning CellData.</param>
        public void SetGridCallback(Func<int, int, CellData> getCellData)
        {
            _getCellData = getCellData;
        }

        /// <summary>
        /// Begins the auto-march loop by transitioning to Walking state.
        /// Initializes the traversal order for the first row and sets the first move target.
        /// </summary>
        public void StartMarching()
        {
            _currentRow = 0;
            _currentColIndex = 0;
            _traversalOrder = GridModel.GetTraversalOrder(_currentRow, _gridConfig.ColumnCount);
            ComputeMoveTarget();
            SetState(HeroState.Walking);
        }

        private void Update()
        {
            switch (_currentState)
            {
                case HeroState.Walking:
                    UpdateWalking();
                    break;
                case HeroState.Attacking:
                    UpdateAttacking();
                    break;
                case HeroState.Collecting:
                    UpdateCollecting();
                    break;
                case HeroState.Idle:
                default:
                    break;
            }
        }

        private void UpdateWalking()
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                _moveTarget,
                _config.WalkSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position, _moveTarget) < 0.01f)
            {
                transform.position = _moveTarget;
                ArrivedAtCell();
            }
        }

        private void UpdateAttacking()
        {
            _attackTimer -= Time.deltaTime;
            if (_attackTimer <= 0f)
            {
                _attackTimer = _config.AttackInterval;
                bool felled = _combat.PerformAttack();
                if (felled)
                {
                    AdvanceToNextCell();
                }
            }
        }

        private void UpdateCollecting()
        {
            // Loot is collected immediately on arrival
            AdvanceToNextCell();
        }

        private void ArrivedAtCell()
        {
            if (_getCellData == null) return;

            int col = _traversalOrder[_currentColIndex];
            CellData cell = _getCellData(_currentRow, col);

            if (cell.Type == CellContent.Tree && cell.TreeData != null)
            {
                _combat.SetTarget(cell.TreeData);
                _attackTimer = _config.AttackInterval;
                SetState(HeroState.Attacking);
            }
            else if (cell.Type == CellContent.Loot)
            {
                SetState(HeroState.Collecting);
            }
            else
            {
                AdvanceToNextCell();
            }
        }

        private void AdvanceToNextCell()
        {
            _currentColIndex++;

            if (_currentColIndex >= _traversalOrder.Length)
            {
                _currentRow++;
                _currentColIndex = 0;
                _traversalOrder = GridModel.GetTraversalOrder(_currentRow, _gridConfig.ColumnCount);
                OnRowAdvanced?.Invoke(_currentRow);
            }

            ComputeMoveTarget();
            SetState(HeroState.Walking);
        }

        private void ComputeMoveTarget()
        {
            int col = _traversalOrder[_currentColIndex];
            _moveTarget = new Vector3(
                col * _gridConfig.CellSize,
                transform.position.y,
                _currentRow * _gridConfig.CellSize
            );
        }

        private void SetState(HeroState newState)
        {
            if (_currentState == newState) return;
            _currentState = newState;
            OnStateChanged?.Invoke(_currentState);
        }
    }
}
