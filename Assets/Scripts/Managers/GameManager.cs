using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Shibala
{
    public class GameManager : MonoBehaviour
    {
        public enum GameState
        {
            GameIntro,
            GameStart,
            GamePlaying,
            GameOver,
            GameEnd,
            LevelStart,
            LevelEnd,
            PlayerTurnStart,
            PlayerTurnEnd,
            HostTurnStart,
            HostTurnEnd,
            GamePaused
            
        }
        public GameState currentGameState = GameState.GameIntro;

        [Header("Camera")]
        [SerializeField] Camera playerCamera = null;
        [SerializeField] Camera tableCamera = null;

        [Header("UI panels")]
        [SerializeField] GameObject uIPanel;
        [SerializeField] UIManager uIManager;
        
        [Header("Level managers")]
        public List<LevelManager> levels = new List<LevelManager>();
        public LevelManager currentLevel;

        [Header("Dice objects")]
        [SerializeField] GameObject[] playerDice;
        [SerializeField] GameObject[] hostDice;

        public static GameManager instance = null;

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
        void Start()
        {
            Debug.Log("Gamemanager started");
            ChangeGameState(GameState.GameStart);
        }
        void Update()
        {
            if (PlayerInput.instance.pausePressed)
            {
                if (currentGameState == GameState.GamePaused)
                {
                    ChangeGameState(GameState.GamePlaying);
                    //uiManager.ShowGamePause();
                }
                else if (currentGameState == GameState.GamePlaying)
                {
                    ChangeGameState(GameState.GamePaused);
                }
            }
        }
        public void ChangeGameState(GameState newState)
        {
            currentGameState = newState;
            switch (newState)
            {
                case GameState.GameIntro:
                    OnGameIntro();
                    break;
                case GameState.GameStart:
                    OnGameStart();
                    break;
                case GameState.GamePlaying:
                    OnGamePlaying();
                    break;
                case GameState.GameOver:
                    OnGameOver();
                    break;
                case GameState.GameEnd:
                    OnGameEnd();
                    break;
                case GameState.LevelStart:
                    OnLevelStart();
                    break;
                case GameState.LevelEnd:
                    OnLevelEnd();
                    break;
                case GameState.PlayerTurnStart:
                    OnPlayerTurnStart();
                    break;
                case GameState.PlayerTurnEnd:
                    OnPlayerTurnEnd();
                    break;
                case GameState.HostTurnStart:
                    OnHostTurnStart();
                    break;
                case GameState.HostTurnEnd:
                    OnHostTurnEnd();
                    break;
                case GameState.GamePaused:
                    OnGamePaused();
                    break;

            }
        }

        void OnGameIntro()
        {
          Debug.Log("GameState: Game Intro");   
        }
        
        void OnGameStart()
        {
            Debug.Log("GameState: Game Start");
        }

        void OnGamePlaying()
        {
            Debug.Log("GameState: Game playing");
            Time.timeScale = 1f;
            playerCamera.enabled = true;
        }

        void OnGameOver()
        {
            Debug.Log("GameState: Game over");
            //show game over screen
        }

        void OnGameEnd()
        {
            Debug.Log("GameState: Game end");
            //show game end screen
        }

        void OnLevelStart()
        {
            Debug.Log("GameState: Level start");
            tableCamera.enabled = true;
            //change player input actions
        }

        void OnLevelEnd()
        {
            Debug.Log("GameState: Level end");
            DiceManager.instance.ResetDiceRolls();
            ChangeGameState(GameState.GamePlaying);

        }
         void OnPlayerTurnStart()
        {
            Debug.Log("GameState: Player turn start");
            foreach(GameObject dice in playerDice)
            {
                dice.SetActive(true);
            }
        }
        void OnPlayerTurnEnd()
        {
            Debug.Log("GameState: Player turn end");
            foreach(GameObject dice in playerDice)
            {
                dice.SetActive(false);
            }
        }
        void OnHostTurnStart()
        {
            Debug.Log("GameState: Host turn start");
            foreach(GameObject dice in hostDice)
            {
                dice.SetActive(true);
            }
        }
        void OnHostTurnEnd()
        {
            Debug.Log("GameState: Host turn end");
            foreach(GameObject dice in hostDice)
            {
                dice.SetActive(false);
            }
        }

        void OnGamePaused()
        {
            Debug.Log("GameState: Game Paused");
            Time.timeScale = 0f;
        }

    }
}
