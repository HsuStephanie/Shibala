using UnityEngine;
using UnityEngine.InputSystem;

namespace Shibala
{
    public class WorldButtonHandler : MonoBehaviour
    {
       

        // Update is called once per frame
        void Update()
        {
            if (Mouse.current == null) return;
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
               Vector2 mousePos = Mouse.current.position.ReadValue();
               Ray ray = Camera.main.ScreenPointToRay(mousePos);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.transform == transform)
                    {
                        Debug.Log("Button pressed");
                    }
                }

            }
        }
    }
}
