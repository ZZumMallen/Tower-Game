using Sirenix.OdinInspector;
using UnityEngine;
using ZTools;

namespace Tower.Game.Scripts.TowerSystem
{
	public class Turret : MonoBehaviour {

		[ReadOnly] public Transform target;

		[Header("Firing System")] 
		[SerializeField] private GameObject bulletPrefab;
		[SerializeField] private float range = 15f;
		[SerializeField] private float fireRate = 1f;
		private float _fireCountdown = 0f;
		
		[Header("Target System")]
		[SerializeField] private float delayTime = 0.0f;
		[SerializeField] private float repeatRate = 0.5f;
		private string _enemyTag = "Enemy";
		
		[Header("Control")]
		[SerializeField] private Transform partToRotate;
		[SerializeField] private float rotationSpeed = 1f;
		[SerializeField] private Transform firePoint;

		private void Start() {
			InvokeRepeating(nameof(UpdateTarget), delayTime, repeatRate);
		}

		private void Update() {
			if (!target) return;
			
			RotateOriginal();
			//RotateNew();

			if (_fireCountdown <= 0f) {
				Shoot();
				_fireCountdown = 1f / fireRate;
			}
			_fireCountdown -= Time.deltaTime;
		}

		private void RotateOriginal() {
			var dir = target.position - transform.position;
			var lookRotation = Quaternion.LookRotation(dir);
			var rotation = lookRotation.eulerAngles;
			partToRotate.rotation = Quaternion.Euler(0f, rotation.y, 0f);
		}

		private void RotateNew() {
			var targetDirection = target.transform.position - gameObject.transform.position;
			var delta = rotationSpeed * Time.deltaTime;
			var newDirection = Vector3.RotateTowards(partToRotate.transform.forward, targetDirection, delta, 0.0f);
			
			partToRotate.rotation = Quaternion.LookRotation(newDirection);
		}

		// ReSharper disable Unity.PerformanceAnalysis
		private void Shoot() {
			var bulletGo =  Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
			var currentBullet = bulletGo.GetComponent<Projectile>();

			if (currentBullet != null) {
				//currentBullet.SetTarget(target);

				currentBullet.Target = target;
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

			if (nearestEnemy != null && shortestDistance <= range) {
				target = nearestEnemy.transform;
			}
			else {
				target = null;
			}
		}

	}

}
