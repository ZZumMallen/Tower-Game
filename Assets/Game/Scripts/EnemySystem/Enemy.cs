using System;
using Tower.Game.Scripts.DamageSystem;
using UnityEngine;
using UnityEngine.AI;

namespace Tower.Game.Scripts.EnemySystem
{
	/// <summary>
	/// Enemy behaviour: movement and what happens when it dies.
	/// Health tracking lives in the <see cref="Health"/> component (Single Responsibility);
	/// Enemy just feeds it the configured values from <see cref="EnemyData"/>.
	///
	/// Two ways an enemy gets its data:
	///  1. Spawned: the spawner calls <see cref="Initialize"/> right after Instantiate
	///     (dependency injection). This is the normal path.
	///  2. Placed in the scene by hand: the serialized fields are used in Start.
	///     Handy for testing a single enemy without a spawner.
	/// </summary>
	[RequireComponent(typeof(NavMeshAgent))]
	[RequireComponent(typeof(Health))]
	public class Enemy : MonoBehaviour {

		[Tooltip("Only used when this enemy is placed in the scene by hand. Spawned enemies get their data from the spawner.")]
		[SerializeField] private EnemyData data;

		[Tooltip("Only used when this enemy is placed in the scene by hand. A prefab can't reference scene objects, so spawned enemies get their target from the spawner.")]
		[SerializeField] private Transform agentTarget;

		private NavMeshAgent _agent;
		private Health _health;
		private bool _isInitialized;

		/// <summary>The data this enemy was configured with.</summary>
		public EnemyData Data => data;

		/// <summary>
		/// Raised when this enemy leaves play for any reason (killed, reached the goal, scene unloaded).
		/// The spawner listens to this to know how many enemies are still alive.
		/// </summary>
		public event Action<Enemy> Despawned;

		private void Awake() {
			_agent = GetComponent<NavMeshAgent>();
			_health = GetComponent<Health>();
		}

		private void OnEnable() {
			_health.Died += OnDied;
		}

		private void OnDisable() {
			_health.Died -= OnDied;
		}

		private void Start() {
			// Already set up by a spawner: nothing to do.
			if (_isInitialized) return;

			// Placed in the scene by hand: fall back to the Inspector values.
			if (data) {
				Initialize(data, agentTarget);
			}
			else {
				Debug.LogWarning($"{name} has no EnemyData assigned and wasn't spawned; using Health's fallback max health.", this);
			}
		}

		/// <summary>
		/// Configures this enemy. Call it straight after Instantiate.
		/// Awake and OnEnable have already run by then, but Start hasn't,
		/// so everything is ready before the enemy's first frame.
		/// </summary>
		public void Initialize(EnemyData enemyData, Transform target) {
			if (!enemyData) {
				Debug.LogError($"{name}: Initialize was called with no EnemyData.", this);
				return;
			}

			data = enemyData;
			agentTarget = target;

			// Health raises HealthChanged here, so the health bar updates to the new max.
			_health.Initialize(data.maxHealth);
			_agent.speed = data.agentSpeed;

			if (!agentTarget) {
				Debug.LogWarning($"{name} has no target to move towards.", this);
			}
			else if (!_agent.isOnNavMesh) {
				Debug.LogWarning($"{name} isn't on the NavMesh. Move its spawn point onto the baked NavMesh.", this);
			}
			else {
				_agent.SetDestination(agentTarget.position);
			}

			_isInitialized = true;
		}

		private void OnDied() {
			Destroy(gameObject);
		}

		private void OnDestroy() {
			Despawned?.Invoke(this);
		}
	}
}
