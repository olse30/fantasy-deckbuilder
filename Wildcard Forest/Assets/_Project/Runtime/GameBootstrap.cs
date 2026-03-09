using UnityEngine;
using WildcardForest.Events;
using WildcardForest.Grid;
using WildcardForest.Hero;

namespace WildcardForest.Runtime
{
    /// <summary>
    /// Wires cross-assembly runtime dependencies at scene start.
    /// Bridges GridManager (Grid assembly) and HeroController (Hero assembly)
    /// to avoid circular assembly references.
    /// </summary>
    [DefaultExecutionOrder(50)]
    public class GameBootstrap : MonoBehaviour
    {
        [Tooltip("The grid manager that spawns and recycles rows")]
        [SerializeField] private GridManager _gridManager;

        [Tooltip("The hero controller that marches through the grid")]
        [SerializeField] private HeroController _heroController;

        [Tooltip("Hero prefab to instantiate if no HeroController exists in scene")]
        [SerializeField] private GameObject _heroPrefab;

        [Header("Shared Assets (injected into hero at runtime)")]
        [Tooltip("Hero configuration asset")]
        [SerializeField] private HeroConfig _heroConfig;

        [Tooltip("Grid configuration asset")]
        [SerializeField] private GridConfig _gridConfig;

        [Tooltip("Event channel raised when a tree is felled")]
        [SerializeField] private TreeFelledEvent _treeFelledEvent;

        private void Start()
        {
            if (_gridManager == null)
            {
                Debug.LogError("[GameBootstrap] GridManager not assigned.");
                return;
            }

            if (_heroController == null)
            {
                Debug.LogError("[GameBootstrap] HeroController not assigned.");
                return;
            }

            // Inject SO refs into hero components (avoids reliance on prefab instance overrides)
            _heroController.Initialize(_heroConfig, _gridConfig);

            var combat = _heroController.GetComponent<HeroCombat>();
            if (combat != null)
            {
                combat.SetConfig(_heroConfig);
                combat.SetTreeFelledEvent(_treeFelledEvent);
            }

            // Wire hero's grid data callback
            _heroController.SetGridCallback(_gridManager.CellDataCallback);

            // Wire hero's row advance event to grid manager
            _heroController.OnRowAdvanced += _gridManager.OnHeroAdvancedRow;

            // Start the hero marching
            _heroController.StartMarching();
            Debug.Log("[GameBootstrap] Hero wired and marching started.");
        }

        private void OnDestroy()
        {
            if (_heroController != null && _gridManager != null)
            {
                _heroController.OnRowAdvanced -= _gridManager.OnHeroAdvancedRow;
            }
        }
    }
}
