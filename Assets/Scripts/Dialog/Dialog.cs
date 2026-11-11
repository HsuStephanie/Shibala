using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class Dialog : MonoBehaviour
    {


        [SerializeField] int currentLine;
        [SerializeField] TextMeshProUGUI Textbox;
        string currentText = "";

        [SerializeField] Button LevelStartButton;
        [SerializeField] Button BacktoPOVButton;
        [SerializeField] Button NextTextButton;

        string[] hostDialog =
        {
            "Looks like someone finally woke up.", //0
            "How did you get here, you ask?", //1
            "Heh. It's not like I know",//2
            "Don't get mad at me. I'm just a humble busker.", //3
            "Look, the trains don't start up again for another few hours", //4
            "Care to pass the time by playing my game?" //5

        };

        void Start()
        {
            NextTextButton.gameObject.SetActive(true);
            ShowLine();
      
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
