using UnityEngine;

namespace Shibala
{
    public class EndScene : MonoBehaviour
    {
        void OnEnable()
        {
            AudioManager.instance.PlayContinousClip(5);
        }
    }
}
