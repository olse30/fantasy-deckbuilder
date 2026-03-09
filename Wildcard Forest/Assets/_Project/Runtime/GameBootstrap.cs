using UnityEngine;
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
