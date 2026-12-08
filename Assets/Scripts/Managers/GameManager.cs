using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
            Instructions,
            GamePaused

        }
        public GameState currentGameState = GameState.GameIntro;
        public static GameManager instance = null;

        [Header("Camera")]
        [SerializeField] Camera playerCamera = null;


        [Header("UI panels")]
        [SerializeField] GameObject mainUICanvas;
        [SerializeField] GameObject tableUICanvas;
        [SerializeField] GameObject hostUICanvas;
        [SerializeField] GameObject instructionsCanvas;
        [SerializeField] GameObject pausePanel;
        [SerializeField] GameObject tablePausePanel;

        [SerializeField] GameObject tableDialogBox;

        [Header("Other scripts")]
        [SerializeField] TableDialog tableDialog;
        [SerializeField] SceneManagementScript sceneManagementScript;
        [SerializeField] AudioManager audioManager;

        public bool isLevelOver = false;
        bool _gameStart = false;
        [SerializeField] bool tableActive;

        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            // DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
            sceneManagementScript = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<SceneManagementScript>();
            audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();

            ChangeGameState(GameState.GameStart);
        }
        void Update()
        {
            StartGamePlay();
            if (PlayerInput.instance.pausePressed)
            {
                if (currentGameState == GameState.GamePaused)
                {
                    ChangeGameState(GameState.GamePlaying);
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
                case GameState.Instructions:
                    OnInstructions();
                    break;
                case GameState.GamePaused:
                    OnGamePaused();
                    break;

            }
        }

        void OnGameIntro()
        {
            Debug.Log("GameState: Game Intro");
            audioManager.PlayContinousClip(7);
        }

        void OnGameStart()
        {
            audioManager.PlayContinousClip(0);
            Debug.Log("GameState: Game Start");
        }

        void OnGamePlaying()
        {
            Debug.Log("GameState: Game playing");
            Time.timeScale = 1f;
            playerCamera.gameObject.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        void OnGameOver()
        {
            Debug.Log("GameState: Game over");

        }

        void OnGameEnd()
        {
            Debug.Log("GameState: Game end");
            audioManager.PlayContinousClip(5);

        }

        void OnLevelStart()
        {
            Debug.Log("GameState: Level start");
            hostUICanvas.SetActive(false);
            tableUICanvas.SetActive(true);
            tableActive = true;

        }

        void OnLevelEnd()
        {
            Debug.Log("GameState: Level end");
            sceneManagementScript.StartSelectedScene(2);
            ChangeGameState(GameState.GamePlaying);
        }
        void OnInstructions()
        {
            Debug.Log("Showing instructions");
            instructionsCanvas.gameObject.SetActive(true);
        }
        void OnGamePaused()
        {
            Debug.Log("GameState: Game Paused");
            Time.timeScale = 0f;
         
            if (pausePanel != null) pausePanel.SetActive(!tableActive);
            if (tablePausePanel != null) tablePausePanel.SetActive(tableActive);

        }
        public void InstructionsButtonPressed()
        {
            ChangeGameState(GameState.Instructions);
        }
        public void PauseGameButtonPressed()
        {
            UIManager.instance.ShowGamePaused();
            ChangeGameState(GameState.GamePaused);

        }
        public void ReturnToGame()
        {
            ChangeGameState(GameState.GamePlaying);
        }
        public void EndGameButtonPressed()
        {
            Debug.Log("End game button pressed");
            if (isLevelOver)
            {
                ChangeGameState(GameState.LevelEnd);
            }
            else
            {
                Debug.Log("Level isn't over yet!");
                tableDialogBox.SetActive(true);
                tableDialog.ShowLine(8);

            }

        }
        public void BacktoMenuButtonPressed()
        {
            ChangeGameState(GameState.GameIntro);
        }

        void StartGamePlay()
        {
            if (_gameStart) return;

            bool keyPressed = Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame;
            bool mousePressed = Mouse.current != null && (
                Mouse.current.leftButton.wasPressedThisFrame ||
                Mouse.current.rightButton.wasPressedThisFrame ||
                Mouse.current.middleButton.wasPressedThisFrame);

            if (keyPressed || mousePressed)
            {
                _gameStart = true;
                ChangeGameState(GameState.GamePlaying);
            }
        }

    }
}
