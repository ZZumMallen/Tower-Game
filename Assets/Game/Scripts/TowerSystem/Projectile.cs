using Tower.Game.Scripts.DamageSystem;
using UnityEngine;
using ZTools;

namespace Tower.Game.Scripts.TowerSystem
{
	public class Projectile : MonoBehaviour {
		[SerializeField] private ProjectileSo data;
		
		private float _speed;
		private int _damage;
		private float _targetHeightOffset = 0.75f;
		private Vector3 _offsetPosition;
		private IDamageable _damageable;

		public Transform Target { get; set; }

		private void Start() {
			_damageable = Target.gameObject.GetComponent<IDamageable>();
			_speed = data.Speed;
			_damage = data.Damage;
			
			var offset = Target.GetComponent<CapsuleCollider>().height * _targetHeightOffset;
			_offsetPosition = Target.position.With(y: offset);
			Debug.Log(offset);
		}

		private void Update() {
			if (!Target) {
				Destroy(gameObject);
				return;
			}

			var dir = _offsetPosition - transform.position;
			var distanceThisFrame = _speed * Time.deltaTime;
			
			if (dir.magnitude <= distanceThisFrame) {
				HitTarget();
				return;
			}
			
			transform.Translate(dir.normalized * distanceThisFrame, Space.World);
		}

		private void HitTarget() {
			_damageable.TakeDamage(_damage);
			Destroy(gameObject);
		}
	}
}
