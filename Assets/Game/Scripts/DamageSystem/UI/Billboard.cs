using UnityEngine;

namespace Tower.Game.Scripts.DamageSystem.UI
{
	/// <summary>
	/// Keeps this transform facing the camera (e.g. a world-space health bar).
	/// Kept separate from the presenter so "face the camera" and "show health"
	/// can be reused and changed independently (Single Responsibility).
	/// </summary>
	public class Billboard : MonoBehaviour {

		[Tooltip("Camera to face. Leave empty to use Camera.main.")]
		[SerializeField] private Camera targetCamera;

		[Tooltip("Tick this if the UI appears mirrored or invisible (facing away).")]
		[SerializeField] private bool flip;

		private void LateUpdate() {
			if (!targetCamera) targetCamera = Camera.main;
			if (!targetCamera) return;

			// Match the camera's rotation instead of LookAt(camera) so every bar
			// stays parallel to the screen and doesn't skew near the edges.
			var forward = targetCamera.transform.forward;
			transform.rotation = Quaternion.LookRotation(flip ? -forward : forward, targetCamera.transform.up);
		}
	}
}
