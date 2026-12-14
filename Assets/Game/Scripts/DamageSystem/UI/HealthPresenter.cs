using System;
using UnityEngine;
using UnityEngine.UIElements; 

namespace Tower.Game.Scripts.DamageSystem.Presenter
{
	[RequireComponent(typeof(PanelRenderer))]

	public class HealthPresenter : MonoBehaviour {
		private int _uiVersion = 0;

		private ProgressBar _healthBar;
		[SerializeField] private GameObject objectToRotate;

		private void Awake()
		{
			GetComponent<PanelRenderer>().RegisterUIReloadCallback(OnUIReload);
		}

        private void Update()
        {
            LookAtMainCamera();
        }

        private void LookAtMainCamera()
        {
			var dir = Camera.main.transform.position - objectToRotate.transform.position;

			objectToRotate.transform.rotation.SetLookRotation(dir);
        }

        private void OnDestroy()
		{
			GetComponent<PanelRenderer>().UnregisterUIReloadCallback(OnUIReload);
		}

		private void OnUIReload(PanelRenderer panelRenderer, VisualElement rootElement, int version) {
			if (_uiVersion == version) return;
			_uiVersion = version;

			_healthBar = rootElement.Q<ProgressBar>("HealthBar");

		    

		}

	}
}
