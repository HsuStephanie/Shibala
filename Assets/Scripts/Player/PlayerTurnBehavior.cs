using UnityEngine;

namespace Shibala
{
    public class PlayerTurnBehavior : MonoBehaviour
    {
        [SerializeField] PlayerInput playerInput;
        [SerializeField] float turnSpeed;

        void Update()
        {
            RotatePlayer();
        }
        void RotatePlayer()
        {
            transform.Rotate(Vector3.up * turnSpeed * Time.deltaTime * playerInput.horizontalInputArrows);
        }
    }
}
