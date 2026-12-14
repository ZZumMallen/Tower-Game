using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Tower.Game.Scripts.DamageSystem.Data
{
    [CreateAssetMenu(fileName = "HealthSO", menuName = "Scriptable Objects/HealthSO")]
    public class HealthSO : ScriptableObject {

        public event Action<float> UpdateHealth;
        
        [SerializeField] private int maxHealth;
        public int MaxHealth => maxHealth;

        private int _currentHealthValue;
        public int CurrentHealth => _currentHealthValue;
        
        private float _currentHealthPercent;
        


        private void OnEnable() {
            _currentHealthValue = maxHealth;
            SendPercentage(_currentHealthValue);
        }
        
        public void Decrement(int amountToDecrement)
        {
            _currentHealthValue -= amountToDecrement;
            SendPercentage(_currentHealthValue);
            Debug.Log($"Decrement {amountToDecrement} to {_currentHealthValue}");
        }

        private void SendPercentage(int current) {

            var ratio = (float)current / maxHealth;
            var percentage = ratio * 100;
            
            Debug.Log($"Health %: {percentage}");
            
            UpdateHealth?.Invoke(percentage);


        }



    }
}