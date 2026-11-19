using UnityEngine;

namespace Shibala
{
    public class ExitTrigger : MonoBehaviour
    {

       
        void OnTriggerEnter(Collider other)
        {
            if (GameManager.instance.currentGameState == GameManager.GameState.GameEnd)
            {
                GameManager.instance.ChangeGameState(GameManager.GameState.GameEnd);
            }


        }
    }
}
