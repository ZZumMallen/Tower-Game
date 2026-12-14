using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Tower.Game.Scripts._Sandbox
{
	public class SandboxTurret : MonoBehaviour
	{
		[SerializeField] private Vector3 rotation = new(0, 1, 0);
		[SerializeField] private float speed = 2f;

		private void Update()
		{
			transform.Rotate(rotation * (speed * Time.deltaTime));
		}






	}
}
