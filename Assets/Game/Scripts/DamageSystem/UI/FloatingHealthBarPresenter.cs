using UnityEngine;
using UnityEngine.UIElements;

namespace Tower.Game.Scripts.DamageSystem.UI
{
	[RequireComponent(typeof(PanelRenderer))]
	public class HealthPresenter : MonoBehaviour {
		private int _uiVersion;

		private void Awake() {
			GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
		}

		private void OnDestroy()
		{
			GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
		}

		private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version) {
			if (_uiVersion == version) return;
			_uiVersion = version;
		}

	}
}
