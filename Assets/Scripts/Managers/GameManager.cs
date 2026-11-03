using System.Collections.Generic;
using UnityEngine;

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
            GamePaused
            
        }
        public GameState currentGameState = GameState.GameIntro;

        [Header("Camera")]
        [SerializeField] Camera playerCamera = null;

        // [Header("UI panels")]
        // [SerializeField] UIManager uIManager;
        
        [Header("Level managers")]
        public List<LevelManager> levels = new List<LevelManager>();
        public LevelManager currentLevel;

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
        }

        void OnGameEnd()
        {
            Debug.Log("GameState: Game end");
        }

        void OnLevelStart()
        {
            Debug.Log("GameState: Level start");
        }

        void OnLevelEnd()
        {
            Debug.Log("GameState: Level end");
        }

        void OnGamePaused()
        {
            Debug.Log("GameState: Game Paused");
            Time.timeScale = 0f;
        }

    }
}
