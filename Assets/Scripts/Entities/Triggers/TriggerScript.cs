using UnityEngine;

namespace Shibala
{
    public class TriggerScript : MonoBehaviour
    {
        [SerializeField] GameObject hostCanvas;

        void OnTriggerStay(Collider other)
        {

            hostCanvas.SetActive(true);

        }
        void OnTriggerExit(Collider other)
        {
            hostCanvas.SetActive(false);
        }
    }
}
