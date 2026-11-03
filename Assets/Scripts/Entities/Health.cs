using System;
using UnityEngine;

namespace Shibala
{
    public class Health : MonoBehaviour
    {
        [SerializeField] float currentHealth;
        public event Action<float> OnHealthChanged;
        public event Action OnDeath;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            bool isSubscribed = OnHealthChanged != null;
            if (isSubscribed)
            {
                OnHealthChanged?.Invoke(currentHealth);
            }
        }


        public void TakeDamage(float amount)
        {
            currentHealth -= amount;
            OnHealthChanged?.Invoke(currentHealth);
            if (currentHealth <= 0f)
            {
                Die();
            }
          
        }
        public void Heal (float amount)
        {
            currentHealth += amount;
            OnHealthChanged?.Invoke(currentHealth);
        }


        public void Die()
        {
            OnDeath?.Invoke();
             Debug.Log("Player died!");
        }

    }
}
