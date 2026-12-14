using Unity.Properties;
using UnityEngine;

namespace Tower.Game.Scripts.TowerSystem
{
    [CreateAssetMenu(fileName = "ProjectileData", menuName = "Scriptable Objects/ProjectileData")]
    public class ProjectileSo : ScriptableObject
    {
        [SerializeField, DontCreateProperty] private float speed = 70f;
        [SerializeField, DontCreateProperty] private int damage = 11;

        public float Speed => speed;
        public int Damage => damage;
    }
}
