using NUnit.Framework.Constraints;
using UnityEngine;

namespace Shibala
{
    public class ExitTrigger : MonoBehaviour
    {

       [SerializeField] GameObject endGameUI;
        void OnTriggerEnter(Collider other)
        {
            if (GameManager.instance.currentGameState != GameManager.GameState.GameEnd)
            {
                GameManager.instance.ChangeGameState(GameManager.GameState.GameEnd);
                endGameUI.gameObject.SetActive(true);
            }



        }
    }
}
