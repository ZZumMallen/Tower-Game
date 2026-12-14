using Tower.Game.Scripts.DamageSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Tower.Game.Scripts.EnemySystem
{
	/// <summary>
	/// Enemy behaviour: movement and what happens when it dies.
	/// Health tracking lives in the <see cref="Health"/> component (Single Responsibility);
	/// Enemy just feeds it the configured max health from <see cref="EnemyData"/>.
	/// </summary>
	[RequireComponent(typeof(NavMeshAgent))]
	[RequireComponent(typeof(Health))]
    public class Enemy : MonoBehaviour {

        [SerializeField] private EnemyData data;
        [SerializeField] private Transform agentTarget;

        private float _maxHealth; 
        private float _currentHealth;
        private NavMeshAgent _agent;
        private Health _health;

		private void Awake() {
			_agent = GetComponent<NavMeshAgent>();
			_health = GetComponent<Health>();

			// Configure health from the data asset. Done in Awake so the value is
			// ready before any health bar reads it in OnEnable/Start.
			if (data) {
				_health.Initialize(data.maxHealth);
			}
			else {
				Debug.LogWarning($"{name} has no EnemyData assigned; using Health's fallback max health.", this);
			}
		}

		private void OnEnable() {
			_health.Died += OnDied;
		}

		private void OnDisable() {
			_health.Died -= OnDied;
		}

		private void Start() {
			_agent.SetDestination(agentTarget.position);
			_agent.speed = data.agentSpeed;
		}

		private void OnDied() {
			Destroy(gameObject);
		}
    }
}
