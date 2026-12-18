using System.Collections.Generic;
using UnityEngine;

namespace Tower.Game.Scripts.SpawnSystem
{
	/// <summary>
	/// A level's list of waves, stored as an asset so you can build and tweak
	/// waves in the Inspector without touching code (data-driven design).
	/// Make one asset per level, or an easy and a hard version of the same level.
	/// </summary>
	[CreateAssetMenu(fileName = "WaveSet", menuName = "Scriptable Objects/Wave Set")]
	public class WaveSetData : ScriptableObject {

		[Tooltip("Waves in the order they play.")]
		public List<Wave> waves = new();

		[Tooltip("Seconds to wait after a wave before the next one starts.")]
		[Min(0f)] public float timeBetweenWaves = 5f;

		[Tooltip("If ticked, the next wave waits until every enemy from the current wave is gone. " +
		         "Enemies that reach the goal must be destroyed for this to work.")]
		public bool waitForWaveCleared;
	}
}
