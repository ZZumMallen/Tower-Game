using Sirenix.OdinInspector;
using UnityEngine;

namespace Tower.Game.Scripts.TowerSystem
{
	public class Turret : MonoBehaviour {
        
		private string _enemyTag = "Enemy";
		private Transform _target;

        [Header("Components to Assign")]
        [SerializeField] private Transform partToRotate;
        [SerializeField] private Transform partToTilt;
        [SerializeField] private Transform firePoint;

        #region data
        [SerializeField] private TurretData data;
		private GameObject _projectilePrefab;
		private float _range;
		private float _fireRate;
        private float _delayTime;
        private float _repeatRate;
		#endregion

		private float _fireCountdown;

		private void Awake()
        {
			_projectilePrefab = data.projectilePrefab;
			_range = data.range;
			_fireRate = data.fireRate;
			_delayTime = data.delayTime;
			_repeatRate = data.repeatRate;
			
        }

        private void Start() {
			InvokeRepeating(nameof(UpdateTarget), _delayTime, _repeatRate);
		}

		private void Update() {
			if (!_target) return;
			Rotate();
			Tilt();
			
			if (_fireCountdown <= 0f) {
				Shoot();
				_fireCountdown = 1f / _fireRate;
			}
			_fireCountdown -= Time.deltaTime;
		}

		private void Rotate() {
			var dir = _target.position - transform.position;
			var lookRotation = Quaternion.LookRotation(dir);
			var rotation = lookRotation.eulerAngles;
			partToRotate.rotation = Quaternion.Euler(0f, rotation.y, 0f);

		}

		private void Tilt()
		{
            var dir = _target.position - transform.position;
            var lookRotation = Quaternion.LookRotation(dir);
            var rotation = lookRotation.eulerAngles;
            partToTilt.rotation = Quaternion.Euler(rotation.x, rotation.y, 0f);
        }

		private void Shoot() {
			var bulletGo =  Instantiate(_projectilePrefab, firePoint.position, firePoint.rotation);
			var currentBullet = bulletGo.GetComponent<Projectile>();

			if (currentBullet != null) {
				currentBullet.Target = _target;
			}
		}

		private void UpdateTarget() {
			var enemies = GameObject.FindGameObjectsWithTag(_enemyTag);
			
			var shortestDistance = float.MaxValue;
			GameObject nearestEnemy = null;
			
			foreach (var enemy in enemies) {
				var distanceToEnemy = Vector3.Distance(transform.position, enemy.transform.position);

				if (distanceToEnemy < shortestDistance) {
					shortestDistance = distanceToEnemy;
					nearestEnemy = enemy;
				}
			}

			if (nearestEnemy != null && shortestDistance <= _range) {
                _target = nearestEnemy.transform;
			}
			else {
                _target = null;
			}
		}

	}

}
