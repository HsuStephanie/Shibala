using UnityEngine;

namespace Shibala
{
    public class AudioManager : MonoBehaviour
    {

        public static AudioManager instance;

        [SerializeField] AudioClip[] audioClips;
        [SerializeField] AudioSource backgroundSource;
        [SerializeField] AudioSource soundEffectsSource;
        [SerializeField] int continuousClipID = 0;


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

        void PlayContinousClip(int clipID)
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

    }
}
