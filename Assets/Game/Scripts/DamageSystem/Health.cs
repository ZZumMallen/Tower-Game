using System;
using UnityEngine;

namespace Tower.Game.Scripts.DamageSystem
{
	/// <summary>
	/// Per-instance health for anything that can take damage.
	///
	/// Max health is *configured* by the owner (e.g. Enemy reads it from EnemyData),
	/// but current health lives here, on the instance. A ScriptableObject is a single
	/// shared asset, so storing current health on it would make every enemy that uses
	/// that asset share one health pool.
	///
	/// Health only tracks numbers and announces changes (Observer pattern via C# events).
	/// It does not know about UI, and it does not decide what "dying" means: it raises
	/// <see cref="Died"/> and lets the owner react (destroy, play VFX, return to a pool...).
	/// </summary>
	public class Health : MonoBehaviour, IHealth, IDamageable {

		[Tooltip("Used only if nothing calls Initialize() (e.g. a test object with no data asset).")]
		[SerializeField, Min(1f)] private float fallbackMaxHealth = 100f;

		private bool _isInitialized;
		private bool _isDead;

		public float Current { get; private set; }
		public float Max { get; private set; }
		public bool IsDead => _isDead;

		public event Action<float, float> HealthChanged;
		public event Action Died;

		private void Awake() {
			if (!_isInitialized) {
				Initialize(fallbackMaxHealth);
			}
		}

		/// <summary>Sets max health and fills current health to max.</summary>
		public void Initialize(float maxHealth) {
			Max = Mathf.Max(1f, maxHealth);
			Current = Max;
			_isDead = false;
			_isInitialized = true;
			HealthChanged?.Invoke(Current, Max);
		}

		public void TakeDamage(float amount) {
			if (_isDead || amount <= 0f) return;

			Current = Mathf.Max(0f, Current - amount);
			HealthChanged?.Invoke(Current, Max);

			if (Current <= 0f) {
				Die();
			}
		}

		public void Die() {
			if (_isDead) return;
			_isDead = true;
			Died?.Invoke();
		}
	}
}
