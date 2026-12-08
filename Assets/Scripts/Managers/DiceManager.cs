using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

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

        [SerializeField] Button rollButton;
        [SerializeField] GameObject tableDialogBox;

        public Dice[] playerDiceRolls;
        public List<int> playerDiceScores = new List<int>();
        public Dice[] hostDiceRolls;
        public List<int> hostDiceScores = new List<int>();

        [Header("Calculated Scores")]
        public int playerScore;
        public int hostScore;



        int _totalRounds = 10;
        public int currentRound;

        public static DiceManager instance;

        [Header("Other scripts")]
        [SerializeField] Health playerHealth;
        [SerializeField] TableDialog tableDialog;
        [SerializeField] DiceImages diceImages;
        [SerializeField] AudioManager audioManager;

        //bools
        bool _isHostTurn;
        bool _waitingForRoll;
        float _rollStartTime;
        bool _lastRound;


        void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        void Start()
        {
            audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();

        }

        void OnEnable()
        {
            _isHostTurn = false;
            _waitingForRoll = false;
            playerScore = 0;
            hostScore = 0;
            currentRound = 1;
            tableDialogBox.SetActive(true);
            tableDialog.ShowLine(0);
        }


        void Update()
        {
            if (!LevelManager.instance.isLevelStarted || !_waitingForRoll)
                return;
            if (Time.time < _rollStartTime + 1f) return; //dice start at rest

            Dice[] current = _isHostTurn ? hostDiceRolls : playerDiceRolls; //adds to private dice[array] depending on if it's the host or player's turn
            if (!AllAtRest(current)) return;

            _waitingForRoll = false; //resolve only once per roll

            List<int> values = current.Select(d => d.GetUpwardFace()).ToList();

            if (_isHostTurn) ResolveHostRoll(values);
            else ResolvePlayerRoll(values);

            //update displays
            UIManager.instance.UpdatePlayerScoreDisplay();
            UIManager.instance.UpdateHostScoreDisplay();
            if (currentRound == 10 && !_lastRound)
            {
                _lastRound = true;

            }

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
            _isHostTurn = false;
            _waitingForRoll = false;
            playerScore = 0;
            hostScore = 0;

        }

        public void ThrowDice()
        {
            ResetDiceRolls();
            PlayDiceSound();
            _waitingForRoll = true;
            _rollStartTime = Time.time;
            foreach (Dice dice in playerDiceRolls)
            {
                dice.gameObject.SetActive(true);

            }
            rollButton.gameObject.SetActive(false);
            StartCoroutine(DeactivateDice(playerDiceRolls));

        }
        public void ThrowHostDice()
        {
            PlayDiceSound();
            _waitingForRoll = true;
            _rollStartTime = Time.time;
            foreach (Dice dice in hostDiceRolls)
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
            diceImages.PlayerTurn();
            RollResult result = EvaluateRoll(values);

            switch (result.type)
            {
                case RollType.NoMatch:
                    Debug.Log("Player: no match, reroll");

                    tableDialogBox.SetActive(true);
                    tableDialog.ShowLine(3);
                    StartCoroutine(WaitToShowDice());
                    break;

                case RollType.FourofAKind:
                    Debug.Log("Player rolled four of a kind. Player wins the round!");
                    tableDialogBox.SetActive(true);
                    tableDialog.ShowLine(1);
                    EndRound(playerWins: true);
                    break;

                default: // Pair or TwoPair
                    playerScore = result.score;
                    Debug.Log($"Player score: {playerScore}");
                    if (playerScore < 6)
                    {
                        tableDialogBox.SetActive(true);
                        tableDialog.ShowLine(5);
                    }
                    if (playerScore > 10)
                    {
                        tableDialogBox.SetActive(true);
                        tableDialog.ShowLine(4);
                    }
                    if (result.type == RollType.TwoPair)
                    {
                        tableDialogBox.SetActive(true);
                        tableDialog.ShowLine(2);
                    }
                    _isHostTurn = true;
                    StartCoroutine(WaitForHostTurn());
                    break;
            }

        }
        void ResolveHostRoll(List<int> values)
        {
            hostDiceScores = values;
            diceImages.HostTurn();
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
            if (currentRound >= _totalRounds)
            {
                if (playerHealth.currentHealth > 0)

                {
                    rollButton.gameObject.SetActive(false);
                    tableDialogBox.SetActive(true);
                    tableDialog.ShowLine(7);
                    GameManager.instance.isLevelOver = true;

                }

                else
                    GameManager.instance.ChangeGameState(GameManager.GameState.GameOver);
            }
            else
            {
                if (!playerWins)
                    playerHealth.TakeDamage(1);
                StartCoroutine(WaitToUpdateRoundNumber());

            }


        }

        IEnumerator DeactivateDice(Dice[] diceList) //after each roll
        {
            yield return new WaitForSeconds(4f);
            for (int i = 0; i < diceList.Length; i++)
            {
                diceList[i].gameObject.SetActive(false);
            }

        }
        IEnumerator WaitForHostTurn()
        {
            yield return new WaitForSeconds(4f);
            ThrowHostDice();

        }

        IEnumerator WaitToUpdateRoundNumber()
        {
            yield return new WaitForSeconds(2);
            currentRound++;
            if (currentRound == 10)
            {
                tableDialogBox.SetActive(true);
                tableDialog.ShowLine(6);
            }
            // Wait until every die has despawned, then hand the turn back to the player
            yield return new WaitUntil(AllDiceDespawned);
            rollButton.gameObject.SetActive(true);
        }

        IEnumerator WaitToShowDice()
        {
            yield return new WaitUntil(AllDiceDespawned);
            rollButton.gameObject.SetActive(true);
        }

        bool AllDiceDespawned()
        {
            foreach (Dice d in hostDiceRolls)
                if (d != null && d.gameObject.activeSelf) return false;

            foreach (Dice d in playerDiceRolls)
                if (d != null && d.gameObject.activeSelf) return false;

            return true;
        }

        void PlayDiceSound()
        {
            audioManager.PlayClip(1);
        }


    }
}
