using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Shibala
{
    public class DiceManager : MonoBehaviour
    {

        public enum RollType
        {
            NoMatch,
            Pair,
            TwoPair,
            FourofAKind
        }
        public struct RollResult
        {
            public RollType type;
            public int score;
        }



        [SerializeField] Dice[] playerDiceRolls;
        [SerializeField] List<int> playerDiceScores = new List<int>();
        [SerializeField] Dice[] hostDiceRolls;
        [SerializeField] List<int> hostDiceScores = new List<int>();

        [Header("Calculated Scores")]
        public int playerScore;
        public int hostScore;

        [SerializeField] int totalRounds = 9;
        [SerializeField] int currentRound;

        public static DiceManager instance;

        //Player health
        [SerializeField] Health playerHealth;

        //bools
        public bool isHostTurn;
        public bool waitingForRoll;

        void Awake()
        {
             if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance =this;
        }
        void Start()
        {
            isHostTurn = false;
            waitingForRoll = false;
            playerScore = 0;
            hostScore = 0;
            currentRound = 0;

        }

        void Update()
        {
            if (!LevelManager.instance.isLevelStarted || !waitingForRoll)
                return;

            Dice[] current = isHostTurn ? hostDiceRolls : playerDiceRolls; //adds to dice[array] depending on if it's the host or player's turn
            if (!AllAtRest(current)) return;

            List<int> values = current.Select(d => d.GetUpwardFace()).ToList();

            if (isHostTurn) ResolveHostRoll(values);
            else ResolvePlayerRoll(values);

            //update displays
            UIManager.instance.UpdatePlayerScoreDisplay();
            UIManager.instance.UpdateHostScoreDisplay();

        }
        static bool AllAtRest(Dice[] dice)
        {
            foreach (Dice d in dice)
                if (d == null || !d.DiceAtRest()) return false;
            return true;
        }


        public void ResetDiceRolls()
        {
            Debug.Log("Dice scores reset");
            playerDiceScores.Clear();
            hostDiceScores.Clear();
            isHostTurn = false;
            waitingForRoll = false;

        }

        public void ThrowDice()
        {
            waitingForRoll = true;
            foreach(Dice dice in playerDiceRolls)
            {
                dice.gameObject.SetActive(true);
                
            }
            StartCoroutine(DeactivateDice(playerDiceRolls));
        }
        public void ThrowHostDice()
        {
            foreach(Dice dice in hostDiceRolls)
            {
                dice.gameObject.SetActive(true);
            }
            StartCoroutine(DeactivateDice(hostDiceRolls));
        }

      
         public static RollResult EvaluateRoll(IList<int> dice)
        {
            // Group by value: biggest groups first, then higher value first
            var groups = dice.GroupBy(d => d)
                             .OrderByDescending(g => g.Count())
                             .ThenByDescending(g => g.Key)
                             .ToList();

            if (groups[0].Count() == 4)
                return new RollResult { type = RollType.FourofAKind, score = 0 };

            // Two pairs: use the higher pair (groups already sorted high to low)
            if (groups.Count == 2 && groups[0].Count() == 2)
                return new RollResult { type = RollType.TwoPair, score = groups[0].Key * 2 };

            // One pair (also covers three of a kind: a,a,a,b -> pair of a, remaining a+b)
            if (groups[0].Count() >= 2)
            {
                int remaining = dice.Sum() - groups[0].Key * 2;
                return new RollResult { type = RollType.Pair, score = remaining };
            }

            return new RollResult { type = RollType.NoMatch, score = 0 };
        }

        void ResolvePlayerRoll(List<int> values)
        {
            playerDiceScores = values;
            RollResult result = EvaluateRoll(values);

            switch (result.type)
            {
                case RollType.NoMatch:
                    Debug.Log("Player: no match, reroll");
                    break;

                case RollType.FourofAKind:
                    Debug.Log("Player rolled four of a kind. Player wins the round!");
                    EndRound(playerWins: true);
                    break;

                default: // Pair or TwoPair
                    playerScore = result.score;
                    Debug.Log($"Player score: {playerScore}");
                    isHostTurn = true;
                    break;
            }
            StartCoroutine(WaitForHostTurn());
        }
        void ResolveHostRoll(List<int> values)
        {
            hostDiceScores = values;
            RollResult result = EvaluateRoll(values);

            switch (result.type)
            {
                case RollType.NoMatch:
                    Debug.Log("Dealer: no pair. Player wins!");
                    EndRound(playerWins: true);
                    break;

                case RollType.FourofAKind:
                    Debug.Log("Dealer rolled four of a kind. Dealer wins!");
                    EndRound(playerWins: false);
                    break;

                default:
                    hostScore = result.score;
                    bool dealerWins = hostScore >= playerScore;
                    Debug.Log($"Dealer score: {hostScore}. {(dealerWins ? "Dealer" : "Player")} wins!");
                    EndRound(playerWins: !dealerWins);
                    break;
            }
           
            
        }

        void EndRound(bool playerWins)
        {
            if (currentRound <=8)
            {
                currentRound ++;
            }

            if (!playerWins)
            {
                playerHealth.TakeDamage(1);
                if (currentRound >= totalRounds)
                {
                    if (playerHealth.currentHealth >=0)
                    GameManager.instance.ChangeGameState(GameManager.GameState.GameEnd);
                }
            }
            // TODO: update UI / win counters
            ResetDiceRolls();
            
            

        }

        IEnumerator DeactivateDice(Dice[] diceList) //after each roll
        {
            yield return new WaitForSeconds(4f);
            waitingForRoll = false;
            for (int i = 0; i < diceList.Length; i ++)
            {
                diceList[i].gameObject.SetActive(false);
            }

        }
        IEnumerator WaitForHostTurn()
        {
            yield return new WaitForSeconds(4f);
            ThrowHostDice();

        }


    }
}
