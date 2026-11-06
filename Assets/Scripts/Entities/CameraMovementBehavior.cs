using UnityEngine;

namespace Shibala
{
    [RequireComponent(typeof(Camera))]
    public class CameraMovementBehavior : MonoBehaviour
    {
       [SerializeField] PlayerInput playerInput;
       [SerializeField] float turnSpeed;
       [SerializeField] bool invertMouse;

       float _camXRotation;

        void Start()
        {
        //   Cursor.lockState = CursorLockMode.Locked;

        }
        void Update()
        {
            RotateCamera();   
        }
        void RotateCamera()
        {
            _camXRotation += Time.deltaTime * playerInput.verticalInputArrows * turnSpeed * (invertMouse? 1: -1);
            _camXRotation = Mathf.Clamp(_camXRotation, -85f, 85f);
            transform.localRotation = Quaternion.Euler(_camXRotation, 0f, 0f);
        }
    }
}
