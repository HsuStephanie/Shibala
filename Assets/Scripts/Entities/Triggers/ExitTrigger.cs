using UnityEngine;

namespace Shibala
{
    public class ExitTrigger : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            UIManager.instance.ShowGameComplete();
            GameManager.instance.ChangeGameState(GameManager.GameState.GameEnd);
        }
    }
}
