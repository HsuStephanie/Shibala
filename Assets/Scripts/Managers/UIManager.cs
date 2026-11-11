using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class UIManager : MonoBehaviour
    {
        [Header("UI Elements")]
        public TextMeshProUGUI playerScore;
        public TextMeshProUGUI hostScore;
        [SerializeField] Slider playerHealthBar;

        [SerializeField] Health playerHealth;

        public Button rollButton;
        public static UIManager instance;

        [SerializeField] GameObject pausePanel;
        [SerializeField] GameObject talkPanel;
     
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
            playerScore.text = "";
            hostScore.text = "";
        }
        public void UpdateHealthDisplay(float currentHealth)
        {
            playerHealthBar.value = currentHealth;
        }
        public void ShowGameOver()
        {
            
        }
        public void ShowGameComplete()
        {
            
        }
        public void ShowGamePaused()
        {
            if (GameManager.instance.currentGameState == GameManager.GameState.GamePaused)
            {
                pausePanel.SetActive(false);
                GameManager.instance.ChangeGameState(GameManager.GameState.GamePlaying);
            }
            else
            {
                pausePanel.SetActive(true);
                GameManager.instance.ChangeGameState(GameManager.GameState.GamePaused);
              }
            
            
            
        }

        public void ShowTalkPanel()
        {
            
        }
        public void UpdatePlayerScoreDisplay()
        {
            playerScore.text = DiceManager.instance.playerScore.ToString();
           
        }
        public void UpdateHostScoreDisplay()
        {
            hostScore.text = DiceManager.instance.hostScore.ToString();
        }


        void OnEnable()
        {
            playerHealth.OnDeath += ShowGameOver;
            playerHealth.OnHealthChanged += UpdateHealthDisplay;

            

        }
        void OnDisable()
        {
            playerHealth.OnDeath -= ShowGameOver;
            playerHealth.OnHealthChanged -= UpdateHealthDisplay;
        }

    }
}
