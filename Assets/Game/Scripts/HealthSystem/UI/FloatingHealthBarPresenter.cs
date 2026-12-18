using UnityEngine;
using UnityEngine.UIElements;

namespace Tower.Game.Scripts.DamageSystem.UI
{
	/// <summary>
	/// Presenter that connects an <see cref="IHealth"/> (the model) to the
	/// FloatingHealthBar UXML (the view) rendered by a world-space PanelRenderer.
	///
	/// Put this on a child GameObject of anything with a Health component.
	/// It only depends on the IHealth interface, so it never needs to change
	/// when new damageable things are added (Open/Closed + Dependency Inversion).
	/// It updates only when HealthChanged fires, not every frame.
	/// </summary>
	[RequireComponent(typeof(PanelRenderer))]
	public class FloatingHealthBarPresenter : MonoBehaviour {

		[Tooltip("Name of the ProgressBar element in the UXML.")]
		[SerializeField] private string progressBarName = "HealthBar";

		[Tooltip("Hide the bar while the object is at full health.")]
		[SerializeField] private bool hideWhenFull;

		[Tooltip("Show \"current / max\" text on the bar.")]
		[SerializeField] private bool showNumbers = true;

		private PanelRenderer _panelRenderer;
		private IHealth _health;
		private ProgressBar _bar;
		private int _uiVersion = -1;

		private void Awake() {
			_panelRenderer = GetComponent<PanelRenderer>();
			// Works for interfaces too: finds the Health component on this object or a parent.
			_health = GetComponentInParent<IHealth>();

			if (_health == null) {
				Debug.LogWarning($"{name}: no IHealth found on this object or its parents.", this);
			}
		}

		private void OnEnable() {
			_panelRenderer.RegisterUIReloadCallback(OnUIReload);
			if (_health != null) _health.HealthChanged += OnHealthChanged;
		}

		private void OnDisable() {
			_panelRenderer.UnregisterUIReloadCallback(OnUIReload);
			if (_health != null) _health.HealthChanged -= OnHealthChanged;
		}

		// Called after the visual tree is (re)built. The tree can be rebuilt at any time
		// (enable, UXML or PanelSettings change, live reload), so look elements up here
		// rather than caching them once in Start.
		private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version) {
			if (_uiVersion == version) return;
			_uiVersion = version;

			_bar = rootElement.Q<ProgressBar>(progressBarName);
			if (_bar == null) {
				Debug.LogWarning($"{name}: no ProgressBar named '{progressBarName}' in the UXML.", this);
				return;
			}

			if (_health != null) Refresh(_health.Current, _health.Max);
		}

		private void OnHealthChanged(float current, float max) => Refresh(current, max);

		private void Refresh(float current, float max) {
			if (_bar == null) return;

			_bar.lowValue = 0f;
			_bar.highValue = max;
			_bar.value = current;
			_bar.title = showNumbers ? $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}" : string.Empty;

			var isFull = current >= max;
			_bar.style.display = hideWhenFull && isFull ? DisplayStyle.None : DisplayStyle.Flex;

			// Lets the USS tint the bar when health is low (see .health-bar--low).
			_bar.EnableInClassList("health-bar--low", max > 0f && current / max <= 0.3f);
		}
	}
}
