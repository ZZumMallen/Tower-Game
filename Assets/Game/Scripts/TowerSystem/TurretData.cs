using Sirenix.OdinInspector;
using UnityEngine;

namespace Tower
{
    [CreateAssetMenu(fileName = "TurretData", menuName = "Scriptable Objects/TurretData")]
    public class TurretData : ScriptableObject
    {
        [Title("Projectile")]
        public GameObject projectilePrefab;
        public float range;
        public float fireRate;

        [Title("Detection")]
        public float delayTime;
        public float repeatRate;
    }
}
