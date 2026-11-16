using UnityEngine;

namespace Shibala
{
    public class BackToMenuButton : MonoBehaviour
    {
        void OnMouseUpAsButton()
        {
            SceneManagementScript.instance.StartSelectedScene(0);
        }
    }
}
