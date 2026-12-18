using UnityEngine;

namespace Tower.Game.Scripts.EnemySystem
{
    /// <summary>
    /// Shared, read-only configuration for a type of enemy.
    /// Every enemy using this asset reads the same values, so it holds *settings*
    /// (max health, speed) and never per-enemy runtime state like current health.
    ///
    /// The prefab is the *body* (model, collider, NavMeshAgent, health bar).
    /// This asset is the *stats*. Keeping them separate means a normal enemy and a boss
    /// can share one prefab with different stats, or use different prefabs.
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
    public class EnemyData : ScriptableObject{

        [Tooltip("The prefab the spawner creates for this enemy type. Its root needs an Enemy component.")]
        public Enemy prefab;

        [Min(1f)] public float maxHealth = 100f;
        public float agentSpeed = 3f;
    }
}
