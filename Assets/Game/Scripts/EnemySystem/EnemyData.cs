using System;
using UnityEngine;

namespace Tower.Game.Scripts.EnemySystem
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Scriptable Objects/EnemyData")]
    public class EnemyData : ScriptableObject{
        
        public float maxHealth;
        public float agentSpeed;

        [NonSerialized] private float _currentHealth;
    }
}
