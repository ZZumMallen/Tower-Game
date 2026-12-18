using Tower.Game.Scripts.DamageSystem;
using UnityEngine;
using UnityEngine.UIElements;

namespace Tower
{
    public class HealthBarView : MonoBehaviour
    {
        [Tooltip("Name of the ProgressBar element in the UXML.")]
        [SerializeField] private string progressBarName = "HealthBar";

        [Tooltip("Hide the bar while the object is at full health.")]
        [SerializeField] private bool hideWhenFull;

        private PanelRenderer _panelRenderer;
        private IHealth _health;
        private VisualElement _healthBar;
        private int _uiVersion = -1;

        private void Awake()
        {
            _panelRenderer = GetComponent<PanelRenderer>();
            // Works for interfaces too: finds the Health component on this object or a parent.
            _health = GetComponentInParent<IHealth>();

            if (_health == null)
            {
                Debug.LogWarning($"{name}: no IHealth found on this object or its parents.", this);
            }
        }

        private void OnEnable()
        {
            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
            if (_health != null) _health.HealthChanged += OnHealthChanged;
        }

        private void OnDisable()
        {
            _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            if (_health != null) _health.HealthChanged -= OnHealthChanged;
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version)
        {
            if (_uiVersion == version) return;
            _uiVersion = version;

            _healthBar = rootElement.Q<VisualElement>("HealthBarFill");
            if (_healthBar == null)
            {
                Debug.LogWarning($"{name}: no ProgressBar named '{progressBarName}' in the UXML.", this);
                return;
            }

            if (_health != null) Refresh(_health.Current, _health.Max);
        }

        private void OnHealthChanged(float current, float max) => Refresh(current, max);

        private void Refresh(float current, float max)
        {
            if (_healthBar == null) return;

            _healthBar.style.width = current;



            var isFull = current >= max;
            _healthBar.style.display = hideWhenFull && isFull ? DisplayStyle.None : DisplayStyle.Flex;

            // Lets the USS tint the bar when health is low (see .health-bar--low).
            _healthBar.EnableInClassList("health-bar--low", max > 0f && current / max <= 0.3f);
        }
    }
}
