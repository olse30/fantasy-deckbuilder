using System.Collections;
using UnityEngine;

namespace WildcardForest.Grid
{
    /// <summary>
    /// Handles tree visual feedback: HP bar, shake on hit, and fall animation on fell.
    /// Attached to each tree prefab instance in the grid.
    /// </summary>
    public class TreeView : MonoBehaviour
    {
        [Tooltip("Transform scaled along X to represent remaining HP")]
        [SerializeField] private Transform _hpBarFill;

        [Tooltip("Particle system played when the tree is felled")]
        [SerializeField] private ParticleSystem _fellParticles;

        private int _maxHp;
        private int _currentHp;
        private Coroutine _shakeCoroutine;
        private Vector3 _originalLocalPosition;
        private Quaternion _originalLocalRotation;
        private Renderer _renderer;

        private void Awake()
        {
            _renderer = GetComponentInChildren<Renderer>();
            _originalLocalPosition = transform.localPosition;
            _originalLocalRotation = transform.localRotation;
        }

        /// <summary>
        /// Initializes the tree view with data from the tree template.
        /// Sets HP, resets all visuals to their default state.
        /// </summary>
        /// <param name="data">The tree data defining max HP.</param>
        public void Initialize(TreeData data)
        {
            _maxHp = data.MaxHp;
            _currentHp = _maxHp;
            UpdateHpBar();
            ShowHpBar(true);

            if (_renderer != null)
                _renderer.enabled = true;

            transform.localRotation = _originalLocalRotation;
        }

        /// <summary>
        /// Current HP of this tree instance.
        /// </summary>
        public int CurrentHp => _currentHp;

        /// <summary>
        /// Index of the object pool this tree belongs to, for correct recycling.
        /// </summary>
        public int PoolIndex { get; set; }

        /// <summary>
        /// Applies damage to the tree, updates the HP bar, shakes the tree,
        /// and triggers the fell sequence if HP reaches zero.
        /// </summary>
        /// <param name="amount">Amount of damage to apply.</param>
        public void TakeDamage(int amount)
        {
            _currentHp -= amount;
            if (_currentHp < 0) _currentHp = 0;

            UpdateHpBar();

            if (_currentHp <= 0)
            {
                PlayFellSequence();
            }
            else
            {
                if (_shakeCoroutine != null)
                    StopCoroutine(_shakeCoroutine);
                _shakeCoroutine = StartCoroutine(ShakeEffect());
            }
        }

        /// <summary>
        /// Resets the tree view to its initial state.
        /// Called by the object pool when re-acquiring this view.
        /// </summary>
        public void ResetView()
        {
            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
                _shakeCoroutine = null;
            }

            _currentHp = 0;
            _maxHp = 0;
            transform.localPosition = _originalLocalPosition;
            transform.localRotation = _originalLocalRotation;

            if (_renderer != null)
                _renderer.enabled = true;

            ShowHpBar(false);
        }

        private void UpdateHpBar()
        {
            if (_hpBarFill == null) return;

            float ratio = _maxHp > 0 ? (float)_currentHp / _maxHp : 0f;
            Vector3 scale = _hpBarFill.localScale;
            scale.x = ratio;
            _hpBarFill.localScale = scale;
        }

        private void ShowHpBar(bool show)
        {
            if (_hpBarFill == null) return;
            _hpBarFill.gameObject.SetActive(show);
        }

        private IEnumerator ShakeEffect()
        {
            Vector3 origin = transform.localPosition;
            float elapsed = 0f;
            const float duration = 0.1f;
            const float magnitude = 0.05f;

            while (elapsed < duration)
            {
                float offsetX = Random.Range(-magnitude, magnitude);
                float offsetZ = Random.Range(-magnitude, magnitude);
                transform.localPosition = origin + new Vector3(offsetX, 0f, offsetZ);
                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = origin;
            _shakeCoroutine = null;
        }

        private void PlayFellSequence()
        {
            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
                _shakeCoroutine = null;
            }

            if (_fellParticles != null)
                _fellParticles.Play();

            StartCoroutine(FellAnimation());
        }

        private IEnumerator FellAnimation()
        {
            Quaternion startRot = transform.localRotation;
            Quaternion endRot = startRot * Quaternion.Euler(90f, 0f, 0f);
            float elapsed = 0f;
            const float duration = 0.3f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                transform.localRotation = Quaternion.Lerp(startRot, endRot, t);
                yield return null;
            }

            transform.localRotation = endRot;

            if (_renderer != null)
                _renderer.enabled = false;
        }
    }
}
