using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Shibala
{
    public class AudioManager : MonoBehaviour
    {

        public static AudioManager instance;

        [SerializeField] AudioClip[] audioClips;
        [SerializeField] AudioSource masterSource;
        [SerializeField] AudioSource backgroundSource;
        [SerializeField] AudioSource soundEffectsSource;
        [SerializeField] int continuousClipID = 0;

        [SerializeField] Slider masterVolumeSlider;
        [SerializeField] Slider musicVolumeSlider;
        [SerializeField] Slider SFXVolumeSlider;

        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        void Start()
        {
            PlayContinousClip(continuousClipID);
        }

        public void PlayClip(int clipID)
        {
            if (clipID < 0 || clipID >= audioClips.Length) return;
            soundEffectsSource.PlayOneShot(audioClips[clipID]);
        }

        public void PlayContinousClip(int clipID)
        {
            if (clipID < 0 || clipID >= audioClips.Length) return;

            backgroundSource.clip = audioClips[clipID];
            backgroundSource.loop = true;
            backgroundSource.Play();
        }
        public void StopContinuousClip()
        {
            backgroundSource.Stop();
        }

        public void SetMasterVolume()
        {
            masterSource.volume = masterVolumeSlider.value;
            Debug.Log("Updating Master volume");
        }
        public void SetMusicVolume()
        {
            backgroundSource.volume = musicVolumeSlider.value;
            Debug.Log("Updating background music volume");
        }
        public void SetSFXVolume()
        {
            soundEffectsSource.volume = SFXVolumeSlider.value;
            Debug.Log("Updating SFX volume");
        }




    }
}
