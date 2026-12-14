using System;

namespace Tower.Game.Scripts.DamageSystem
{
	/// <summary>
	/// Read-only view of something that has health.
	/// UI (and anything else that only needs to *observe* health) depends on this
	/// instead of a concrete class, so the same health bar works on enemies,
	/// towers, the player's base, etc. (Dependency Inversion / Interface Segregation.)
	/// </summary>
	public interface IHealth {
		float Current { get; }
		float Max { get; }

		/// <summary>Raised whenever Current or Max changes. Args: (current, max).</summary>
		event Action<float, float> HealthChanged;
	}
}
