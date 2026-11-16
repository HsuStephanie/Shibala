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
        public TextMeshProUGUI roundNumberText;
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
            roundNumberText.text = "Round: "+ DiceManager.instance.currentRound;
        }
        void LateUpdate()
        {
            UpdateRoundNumberDisplay();
        }
        public void UpdateHealthDisplay(float currentHealth)
        {
            playerHealthBar.value = currentHealth;
        }
        public void ShowGameOver()
        {
            Debug.Log("You died! Game over");
        }
        public void ShowGameComplete()
        {
            Debug.Log("Congratulations, you won!");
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
        public void UpdateRoundNumberDisplay()
        {
            roundNumberText.text = "Round: "+ DiceManager.instance.currentRound.ToString();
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
