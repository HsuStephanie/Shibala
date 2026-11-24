using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class InstructionText : MonoBehaviour
    {
        [SerializeField] Button nextButton;
        [SerializeField] Button backButton;
        [SerializeField] Button closeButton;
        [SerializeField] TextMeshProUGUI textBox;
        [SerializeField] int currentLine;

        [SerializeField] Sprite[] instructionImages;
        [SerializeField] Image currentImage;


        string[] instructionText =
        {
            "Shibala is a dice game where players win by beating the host's score",
            "Players roll 4 dice each. If two dice are matching, the score is the sum of the remaining dice",
            "If two pairs are rolled. The higher of the two pairs becomes the score",
            "Rolling 4 of a kind is an automatic win",
            "If you don't roll any pairs, you re-roll",
            "Players go first, then the host. If the host fails to roll a pair, or scores lower than the player, the player wins the round"

        };
        void Start()
        {
            currentLine = 0;
            ShowLine();
        }

        // Update is called once per frame
        void Update()
        {
            if (currentLine ==0)
            {
                backButton.gameObject.SetActive(false);
            }
            if (currentLine >0)
            {
                backButton.gameObject.SetActive(true);
            }
           
        }

        public void NextLine()
        {
            currentLine++;
            if (currentLine >= instructionText.Length)
            {
                currentLine = instructionText.Length-1;
                CloseInstructions();
            }
            else
            ShowLine();
        }
        public void LastLine()
        {
            currentLine--;
            if (currentLine < 0)
            {
                currentLine = instructionText.Length+1;
            }
            ShowLine();
        }

        void ShowLine()
        {
            textBox.text = instructionText[currentLine];
            currentImage.sprite = instructionImages[currentLine];

            
        }

        void CloseInstructions()
        {
            closeButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
        }

    }
}
