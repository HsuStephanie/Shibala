using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shibala
{
    public class SceneManagementScript : MonoBehaviour
    {
        public static SceneManagementScript instance;
        
        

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

        public void StartSelectedScene(int scene)
        {
            SceneManager.LoadScene(scene);
        }
        public void StartGame()
        {
            SceneManager.LoadScene(1);
        }
        public void ExitGame()
        {

            if (!UnityEditor.EditorApplication.isPlaying)
            {
                Application.Quit();
            }
            else
            return;
        }
    }
}
