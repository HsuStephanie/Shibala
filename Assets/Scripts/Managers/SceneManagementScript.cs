using UnityEngine;
using UnityEngine.SceneManagement;

namespace Shibala
{
    public class SceneManagementScript : MonoBehaviour
    {
        public static SceneManagementScript instance;
        
        

        void Awake()
        {
            if (instance != null)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
        }
        public void StartSelectedScene(int scene)
        {
            SceneManager.LoadScene(scene);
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
