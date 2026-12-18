using System;
using Tower.Game.Scripts.DamageSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Tower.Game.Scripts.EnemySystem
{
	[RequireComponent(typeof(NavMeshAgent))]
	[RequireComponent(typeof(Health))]
    public class Enemy : MonoBehaviour {

        [SerializeField] private EnemyData data;
        [SerializeField] private Transform agentTarget;

        public static event Action<GameObject> OnEnemyActive;
        public static event Action<GameObject> OnEnemyInactive;

        private float _maxHealth; 
        private float _currentHealth;
        private NavMeshAgent _agent;
        private Health _health;

		private void Awake() {
			_agent = GetComponent<NavMeshAgent>();
			_health = GetComponent<Health>();

			if (data) {
				_health.Initialize(data.maxHealth);
			}
			else {
				Debug.LogWarning($"{name} has no EnemyData assigned; using Health's fallback max health.", this);
			}
		}

		private void OnEnable() {
			_health.Died += OnDied;
			OnEnemyActive?.Invoke(gameObject);
		}

		private void OnDisable() {
			_health.Died -= OnDied;
			OnEnemyInactive?.Invoke(gameObject);
		}

		private void Start() {
			OnEnemyActive?.Invoke(gameObject);
			_agent.SetDestination(agentTarget.position);
			_agent.speed = data.agentSpeed;
		}

		private void OnDied() {
			Destroy(gameObject);
		}
    }
}
