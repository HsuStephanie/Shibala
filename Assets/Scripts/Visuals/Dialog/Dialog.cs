using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class Dialog : MonoBehaviour
    {


        [SerializeField] int currentLine;
        [SerializeField] TextMeshProUGUI Textbox;
        [SerializeField] Button LevelStartButton;
        [SerializeField] Button BacktoPOVButton;
        [SerializeField] Button NextTextButton;
        [SerializeField] Button closeDialogButton;

        //pause button disabled
        [SerializeField] Button pauseButton;

        string[] hostDialog =
        {
            "You look a little lost", //1
            "Where are we?", //2
            "This is the Ho Feng night market.",//3
            "If you're trying to get to Taipei, you took a wrong turn somewhere", //4
            "Don't get mad at me. I'm just a humble busker.", //5
            "Look, the only way you'll get out of here is by train...but the next one doesn't come for another hour", //6
            "Care to pass the time by playing my game?" //7

        };

        string[] hostDialog1 =
        {
            "Hey, what's the rush? Why don't you stay a little longer?"
        };


        void Start()
        {
            NextTextButton.gameObject.SetActive(true);
            ShowLine();

        }

        void OnEnable()
        {
            if (pauseButton != null) pauseButton.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            if (pauseButton != null) pauseButton.gameObject.SetActive(true);
        }

        public void NextLine()
        {
            currentLine++;

            if (currentLine >= hostDialog.Length)
            {
                currentLine = hostDialog.Length - 1;   // keep the last line on screen
                ShowLevelStartButtons();
            }
            else
            {
                ShowLine();
            }
        }
        void ShowLine()
        {
            Textbox.text = hostDialog[currentLine];
        }

        void ShowLevelStartButtons()
        {
            LevelStartButton.gameObject.SetActive(true);
            BacktoPOVButton.gameObject.SetActive(true);
            NextTextButton.gameObject.SetActive(false);
        }


    }
}
