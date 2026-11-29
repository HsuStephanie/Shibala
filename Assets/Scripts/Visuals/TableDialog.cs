using System.Collections;
using TMPro;
using UnityEngine;

namespace Shibala
{
    public class TableDialog : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI tableDialogtext;
        [SerializeField] float WaitToCloseTextTime = 2f;

        public string[] tableDialog=
        {
            "Let's play 10 rounds and I'll pay for your ticket home. What do you say?", //0
            "Four of a kind, that's a great roll", //1
            "Two pairs, you take the higher", //2
            "No pairs, roll again", //3
            "That's a good roll", //4
            "You rolled pretty low", //5
            "Last round, make it count!", //6
            "Sigh, I guess I made you a promise. Here's your ticket", //7
            "Hey, let's play a litle longer. What do you say?"//8
        };

        public void ShowLine(int line)
        {
            Debug.Log(tableDialog[line]);
            tableDialogtext.text = tableDialog[line];
            StartCoroutine(WaitToCloseText());
        }

        IEnumerator WaitToCloseText()
        {
            yield return new WaitForSeconds(WaitToCloseTextTime);
            gameObject.SetActive(false);
        }


    }
}
