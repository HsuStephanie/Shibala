using System;
using UnityEngine;
using UnityEngine.Events;

namespace Shibala
{
    public class DiceImages : MonoBehaviour
    {
        [SerializeField] UnityEvent OnPlayerTurn;
        [SerializeField] UnityEvent OnHostTurn;
        
        public Sprite[] availableDice;

        public void PlayerTurn() => OnPlayerTurn?.Invoke();
        public void HostTurn() => OnHostTurn?.Invoke();

    }
}
