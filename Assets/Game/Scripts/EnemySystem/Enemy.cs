using Tower.Game.Scripts.DamageSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Tower.Game.Scripts.EnemySystem
{
	[RequireComponent(typeof(NavMeshAgent))]
    public class Enemy : MonoBehaviour, IDamageable {
	    
        [SerializeField] private EnemyData data;
        [SerializeField] private Transform agentTarget;
        
        private NavMeshAgent _agent;

        private float _maxHealth; 
        private float _currentHealth;

		private void Awake() {
			_agent = GetComponent<NavMeshAgent>();
		}

		private void OnEnable() {
			_maxHealth = data.maxHealth;
		}

		private void Start() {
			_currentHealth = _maxHealth;
			_agent.SetDestination(agentTarget.position);
			_agent.speed = data.agentSpeed;
		}

		public void TakeDamage(float amount) {
			var newHealth = _currentHealth - amount;
			_currentHealth = newHealth;

			if (_currentHealth <= 0) {
				Die();
			}
		}
		
		public void Die() {
			Destroy(gameObject);
		}
    }

	
}
