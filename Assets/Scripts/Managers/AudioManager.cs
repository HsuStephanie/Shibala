using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace Shibala
{
    public class AudioManager : MonoBehaviour
    {

        public static AudioManager instance;

        [SerializeField] AudioClip[] audioClips;

        public AudioSource backgroundSource;
        public AudioSource soundEffectsSource;
        [SerializeField] int continuousClipID = 0;

        [SerializeField] AudioMixer mixer;   // assign in Inspector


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

            // inside Start():
            mixer.GetFloat("musicVolume", out float m);
            mixer.GetFloat("MasterVolume", out float ms);
            Debug.Log($"musicVolume={m} dB, MasterVolume={ms} dB");
            PlayContinousClip(continuousClipID);

        }

        public void PlayClip(int clipID)
        {
            if (clipID < 0 || clipID >= audioClips.Length) return;
            soundEffectsSource.PlayOneShot(audioClips[clipID]);
        }

        public void PlayContinousClip(int clipID)
        {
            if (clipID < 0 || clipID >= audioClips.Length)
            {
                Debug.LogWarning($"No clip at index {clipID} (array length: {audioClips?.Length ?? 0})", this);
                return;
            }
            if (backgroundSource == null)
            {
                Debug.LogWarning("backgroundSource is not assigned", this);
                return;
            }


            backgroundSource.clip = audioClips[clipID];
            backgroundSource.loop = true;
            backgroundSource.Play();
            Debug.Log($"Playing {backgroundSource.clip.name}, isPlaying: {backgroundSource.isPlaying}, volume: {backgroundSource.volume}", this);

        }
        public void StopContinuousClip()
        {
            backgroundSource.Stop();
        }







    }
}
