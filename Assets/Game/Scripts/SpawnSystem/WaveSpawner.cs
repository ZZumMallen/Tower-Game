using System;
using System.Collections;
using System.Collections.Generic;
using Tower.Game.Scripts.EnemySystem;
using UnityEngine;

namespace Tower.Game.Scripts.SpawnSystem
{
	/// <summary>
	/// Plays a <see cref="WaveSetData"/>: spawns each wave's enemies at the spawn point
	/// and sends them to the goal.
	///
	/// How an enemy gets its ScriptableObject data:
	///   1. Instantiate the prefab stored on the EnemyData (Awake/OnEnable run now).
	///   2. Call enemy.Initialize(data, goal) straight away (before Start runs).
	/// This is dependency injection: the spawner hands the enemy what it needs,
	/// instead of the enemy searching the scene for it.
	///
	/// The spawner only decides *when* and *what* to spawn. It doesn't know how
	/// an enemy moves or takes damage (Single Responsibility). It tells the rest of
	/// the game what's happening through events (Observer), so a wave counter in
	/// UI Builder can listen without the spawner knowing the UI exists.
	/// </summary>
	public class WaveSpawner : MonoBehaviour {

		[SerializeField] private WaveSetData waveSet;

		[Tooltip("Where enemies appear. Must be on the baked NavMesh.")]
		[SerializeField] private Transform spawnPoint;

		[Tooltip("Where enemies walk to.")]
		[SerializeField] private Transform goal;

		[Tooltip("Start the first wave as soon as Play mode starts. Untick to start from a button later.")]
		[SerializeField] private bool startOnPlay = true;

		private readonly HashSet<Enemy> _aliveEnemies = new();
		private Coroutine _wavesRoutine;

		/// <summary>Raised when a wave starts. Gives (wave number starting at 1, total waves).</summary>
		public event Action<int, int> WaveStarted;

		/// <summary>Raised once the last wave has finished spawning (and been cleared, if that option is on).</summary>
		public event Action AllWavesCompleted;

		public int AliveEnemyCount => _aliveEnemies.Count;
		public bool IsRunning => _wavesRoutine != null;

		private void Start() {
			if (startOnPlay) StartWaves();
		}

		/// <summary>Starts playing the waves. Does nothing if they're already running.</summary>
		public void StartWaves() {
			if (IsRunning) return;

			if (!waveSet || waveSet.waves.Count == 0) {
				Debug.LogError($"{name}: no Wave Set assigned, or it has no waves.", this);
				return;
			}
			if (!spawnPoint || !goal) {
				Debug.LogError($"{name}: assign both Spawn Point and Goal.", this);
				return;
			}

			_wavesRoutine = StartCoroutine(RunWaves());
		}

		private IEnumerator RunWaves() {
			var waves = waveSet.waves;

			for (var i = 0; i < waves.Count; i++) {
				WaveStarted?.Invoke(i + 1, waves.Count);
				yield return SpawnWave(waves[i]);

				if (waveSet.waitForWaveCleared) {
					yield return new WaitUntil(() => _aliveEnemies.Count == 0);
				}

				var isLastWave = i == waves.Count - 1;
				if (!isLastWave) {
					yield return new WaitForSeconds(waveSet.timeBetweenWaves);
				}
			}

			_wavesRoutine = null;
			AllWavesCompleted?.Invoke();
		}

		private IEnumerator SpawnWave(Wave wave) {
			// Cache the wait object so we don't allocate one per enemy.
			var betweenSpawns = new WaitForSeconds(wave.spawnInterval);

			for (var n = 0; n < wave.count; n++) {
				SpawnEnemy(wave.enemy);

				var isLastEnemy = n == wave.count - 1;
				if (!isLastEnemy) yield return betweenSpawns;
			}
		}

		private void SpawnEnemy(EnemyData data) {
			if (!data || !data.prefab) {
				Debug.LogError($"{name}: a wave has no EnemyData, or that EnemyData has no prefab.", this);
				return;
			}

			// Instantiate with the Enemy component type gives back the Enemy directly,
			// so there's no GetComponent call and no chance of a missing component.
			var enemy = Instantiate(data.prefab, spawnPoint.position, spawnPoint.rotation);
			enemy.name = $"{data.name} {_aliveEnemies.Count + 1}";
			enemy.Initialize(data, goal);

			_aliveEnemies.Add(enemy);
			enemy.Despawned += OnEnemyDespawned;
		}

		private void OnEnemyDespawned(Enemy enemy) {
			enemy.Despawned -= OnEnemyDespawned;
			_aliveEnemies.Remove(enemy);
		}
	}
}
