using UnityEngine;

namespace Tower.Game.Scripts._Sandbox
{
	public class Rotator : MonoBehaviour
	{
		private float _speed = 1f;
		[SerializeField] private GameObject target;
		[SerializeField] private GameObject barrel;

		private float _singleStep;
		private float _maxMagDelta;
		private Transform _childTransform;


		private void Start()
		{
			_maxMagDelta = 0.0f;
			ListTransforms();
		}

		private void ListTransforms() {
			var allTransforms = GetComponentsInChildren<Transform>(true);


			for (var i = 1; i < allTransforms.Length; i++)
			{
				var childOnly = allTransforms[i];
				Debug.Log($"Index: {i} - {childOnly}");
			}
		}

		private void Update()
		{
			RotateHorizontalTowardsTarget(target);
			//RotateVerticalTowardsTarget( target);
			
		}

		private void RotateHorizontalTowardsTarget(GameObject currentTarget) {
			var targetDirection = currentTarget.transform.position - gameObject.transform.position;
			var delta = _speed * Time.deltaTime;
			var newDirection = Vector3.RotateTowards(gameObject.transform.forward, targetDirection, delta, _maxMagDelta);
			
			transform.rotation = Quaternion.LookRotation(newDirection);
		}

		private void RotateVerticalTowardsTarget(GameObject currentTarget) {

			var targetDirection = currentTarget.transform.position - _childTransform.position;
			var delta = _speed * Time.deltaTime;
			var newDirection = Vector3.RotateTowards(_childTransform.position, targetDirection, delta, _maxMagDelta);
			
			transform.rotation = Quaternion.LookRotation(newDirection);
		}








	}
}
