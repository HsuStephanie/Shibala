using System.Collections.Generic;
using UnityEngine;

namespace Shibala
{
    public class DiceManager : MonoBehaviour
    {
        [SerializeField] GameObject dicePrefab;
        [SerializeField] Dice[] playerDiceRolls;
        [SerializeField] List<int> playerDiceScores = new List<int>();
        [SerializeField] Dice[] hostDiceRolls;
        [SerializeField] List<int> hostDiceScores = new List<int>();


        public static DiceManager instance;

        void Awake()
        {
              if (instance == null)
            {
                instance = this;
            }
            else if (instance != null)
            {
                Destroy(gameObject);
            }
        }


        public void UpdatePlayerDiceRolls()
        {
            foreach (Dice dice in playerDiceRolls)
            {
                if (dice != null && dice.DiceAtRest())
                {
                    dice.DiceScore();
                    playerDiceScores.Add(dice.rolledValue);
                }
                else return;
                
            }
        }
        public void UpdateHostDiceRolls()
        {
            foreach (Dice dice in hostDiceRolls)
            {
                if (dice != null && dice.DiceAtRest())
                {
                    dice.DiceScore();
                     hostDiceScores.Add(dice.rolledValue);
                }
                else return;
               
            }
        }

        public void ResetDiceRolls()
        {
            playerDiceScores.Clear();
            hostDiceScores.Clear();
        }








    }
}
