using UnityEngine;

namespace Shibala
{
    public class EndScene : MonoBehaviour
    {
        [SerializeField] AudioManager audioManager;
        
        void Start()
        {
            audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();
        }
        
        void OnEnable()
        {
            audioManager.PlayContinousClip(5);
        }
    }
}
