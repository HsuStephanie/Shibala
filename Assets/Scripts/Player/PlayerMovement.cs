using UnityEngine;

namespace Shibala
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] PlayerInput _playerInput;

        [Header("Player Movement")]
        [SerializeField] float moveSpeed = 5f;
        
    
        CharacterController _characterController;
        void Awake()
        {
            // DontDestroyOnLoad(gameObject);
        }
        void Start()
        {
            _characterController = GetComponent<CharacterController>();
        }
        void Update()
        {
            MovePlayer();
        }

        private void MovePlayer()
        {
        //    Debug.Log($"v={_playerInput.verticalInput} h={_playerInput.horizontalInput}");
            Vector3 move = transform.forward * _playerInput.verticalInputWASD + transform.right * _playerInput.horizontalInputWASD;
            _characterController.Move(move * moveSpeed * Time.deltaTime);
            
        }
    }
}
