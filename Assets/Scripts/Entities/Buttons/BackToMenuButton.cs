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
        void OnMouseUpAsButton()
        {
            sceneManagementScript.StartSelectedScene(0);
        }
    }
}
