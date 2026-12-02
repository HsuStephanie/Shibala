using UnityEngine;

namespace Shibala
{
    public class TestSFX : MonoBehaviour
    {
        [SerializeField] AudioSource SFXAudioSource;
        [SerializeField] AudioClip audioClip;

    
        void OnMouseUp()
        {
            SFXAudioSource.PlayOneShot(audioClip);
        }
    }
}
