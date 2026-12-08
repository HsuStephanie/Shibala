using UnityEngine;

namespace Shibala
{
    public class ButtonScript : MonoBehaviour
    {
        [SerializeField] AudioManager audioManager;
        [SerializeField] SceneManagementScript sceneManagementScript;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            audioManager = GameObject.FindGameObjectWithTag("AudioManager").GetComponent<AudioManager>();
            sceneManagementScript = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<SceneManagementScript>();
        }

        
        public void PlaySound()
        {
            audioManager.PlayClip(4);
        }

        public void StartScene(int sceneNumber)
        {
            sceneManagementScript.StartSelectedScene(sceneNumber);
        }
    }
}
