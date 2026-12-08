using UnityEngine;

namespace Shibala
{
    public class BackToMenuButton : MonoBehaviour
    {
        [SerializeField] SceneManagementScript sceneManagementScript;

        void Start()
        {
            sceneManagementScript = GameObject.FindGameObjectWithTag("SceneManager").GetComponent<SceneManagementScript>();
        }
        public void BackToMenu()
        {
            GameManager.instance.BacktoMenuButtonPressed();
            sceneManagementScript.StartSelectedScene(0);
            
        }
    }
}
