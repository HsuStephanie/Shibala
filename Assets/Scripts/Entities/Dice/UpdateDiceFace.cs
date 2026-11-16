using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class UpdateDiceFace : MonoBehaviour
    {
        DiceImages diceImages;
        [SerializeField] int diceFaceNumber; //number on the face
        [SerializeField] int diceInList; //which actual dice is being looked at

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            diceImages = gameObject.GetComponentInParent<DiceImages>();
        }

        public void PlayerDiceFaces()
        {
        
            Debug.Log(DiceManager.instance.playerDiceScores[diceInList]);
            diceFaceNumber = DiceManager.instance.playerDiceScores[diceInList];
            gameObject.GetComponent<Image>().sprite = diceImages.availableDice[diceFaceNumber-1];
        }
        public void HostDiceFaces()
        {
            Debug.Log("Update host dice images");
           diceFaceNumber = DiceManager.instance.hostDiceScores[diceInList];
            gameObject.GetComponent<Image>().sprite = diceImages.availableDice[diceFaceNumber-1];
        }

    }
}
