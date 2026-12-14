using UnityEngine;

namespace Tower.Game.Scripts.EnemySystem
{
    /// <summary>
    /// Shared, read-only configuration for a type of enemy.
    /// Every enemy using this asset reads the same values, so it holds *settings*
    /// (max health, speed) and never per-enemy runtime state like current health.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
    public class EnemyData : ScriptableObject{

        [Min(1f)] public float maxHealth = 100f;
        public float agentSpeed;
    }
}
