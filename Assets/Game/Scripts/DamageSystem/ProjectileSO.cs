using UnityEngine;

namespace Tower.Game.Scripts.DamageSystem
{
    [CreateAssetMenu(fileName = "ProjectileSo", menuName = "Scriptable Objects/ProjectileSO")]
    public class ProjectileSo : ScriptableObject
    {
        [SerializeField] private float speed = 70f;
        [SerializeField] private int damage = 11;

        public float Speed => speed;
        public int Damage => damage;
    }
}
