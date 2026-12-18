using System;
using Tower.Game.Scripts.EnemySystem;
using UnityEngine;

namespace Tower.Game.Scripts.SpawnSystem
{
	/// <summary>
	/// One wave: which enemy, how many, and how far apart they spawn.
	///
	/// This is a plain [Serializable] class, not a ScriptableObject, because a wave
	/// only makes sense inside its <see cref="WaveSetData"/>. It shows up as an
	/// editable entry in that asset's list, so there's no extra asset per wave.
	///
	/// Later, to mix enemy types in one wave, swap the single enemy for a list of
	/// "groups" (enemy + count + interval) without touching the spawner's callers.
	/// </summary>
	[Serializable]
	public class Wave {

		[Tooltip("Which enemy type this wave spawns.")]
		public EnemyData enemy;

		[Tooltip("How many enemies spawn in this wave.")]
		[Min(1)] public int count = 1;

		[Tooltip("Seconds between each enemy spawning in this wave.")]
		[Min(0f)] public float spawnInterval = 1f;
	}
}
