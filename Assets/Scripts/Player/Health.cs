using System;
using UnityEngine;

namespace Shibala
{
    public class Health : MonoBehaviour
    {
        public int currentHealth { get; private set; }

        public event Action<float> OnHealthChanged;
        public event Action OnDeath;
        [SerializeField] AudioManager audioManager;

        int maxHealth = 10;

        void Awake()
        {
            currentHealth = 10;
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            bool isSubscribed = OnHealthChanged != null;
            if (isSubscribed)
            {
                OnHealthChanged?.Invoke(currentHealth);
            }
            audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();
        }

        public void TakeDamage(int amount = 1)
        {
            Debug.Log("Player took damage");
            audioManager.PlayClip(2);
            currentHealth -= amount;
            OnHealthChanged?.Invoke(currentHealth);
            if (currentHealth <= 0f)
            {
                Die();
            }

        }
        public void Heal(int amount = 1)
        {
            if (currentHealth < maxHealth)
            {
                currentHealth += amount;
                OnHealthChanged?.Invoke(currentHealth);
            }

        }


        public void Die()
        {
            OnDeath?.Invoke();
            Debug.Log("Player died!");
        }

    }
}
