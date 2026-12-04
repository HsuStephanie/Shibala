using UnityEngine;


namespace Shibala
{
    public class UIVolumeSlider : MonoBehaviour
    {
        [SerializeField] protected AudioManager audioManager;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected virtual void Start()
        {
             if (audioManager == null)
            {
                audioManager = GameObject.FindGameObjectWithTag("AudioManager")
                                         .GetComponent<AudioManager>();
            }
        }

        public virtual void SetVolume()
        {
        }

        
    }
}
