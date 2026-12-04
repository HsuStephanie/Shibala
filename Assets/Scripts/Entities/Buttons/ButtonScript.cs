using UnityEngine;

namespace Shibala
{
    public class ButtonScript : MonoBehaviour
    {
        [SerializeField] AudioManager audioManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();

        }

        
        public void PlaySound()
        {
            audioManager.PlayClip(4);
        }
    }
}
