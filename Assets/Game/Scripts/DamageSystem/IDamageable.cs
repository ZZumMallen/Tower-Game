namespace Tower.Game.Scripts.DamageSystem
{
	public interface IDamageable {
		void TakeDamage(float amount);
		void Die();
	}
}
