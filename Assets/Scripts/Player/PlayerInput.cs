using UnityEngine;
using UnityEngine.InputSystem;

namespace Shibala
{
    [DefaultExecutionOrder(-100)]
    public class PlayerInput : MonoBehaviour
    {
        public static PlayerInput instance { get; set; }
        public float horizontalInput { get; private set; }
        public float verticalInput { get; private set; }
        public float mouseX { get; private set; }
        public float mouseY { get; private set; }

        public bool activatePressed { get; private set; }

        public bool pausePressed { get; private set; }

        [Header("References")]
        [SerializeField] InputActionReference moveAction;
        [SerializeField] InputActionReference lookAction;
        [SerializeField] InputActionReference activateAction;
        [SerializeField] InputActionReference pauseAction;

        private bool clear;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
            }
            else if (instance != null)
            {
                Destroy(gameObject);
            }
        }
        private void OnEnable()
        {
            moveAction.action.Enable();
            lookAction.action.Enable();
            activateAction.action.Enable();
            pauseAction.action.Enable();
        }
        private void OnDisable()
        {
             moveAction.action.Disable();
            lookAction.action.Disable();
            activateAction.action.Disable();
            pauseAction.action.Disable();
        }

        private void Update()
        {
            ClearInputs();
            ProcessInputs();
        }
        private void LateUpdate()
        {
            clear = true;
        }

        private void ProcessInputs()
        {
            pausePressed |= pauseAction.action.WasPressedThisFrame();
            if (GameManager.instance.currentGameState != GameManager.GameState.GamePlaying)
            return;
            
            Vector2 move = moveAction.action.ReadValue<Vector2>();
            Vector2 look = lookAction.action.ReadValue<Vector2>();

            horizontalInput = move.x;
            verticalInput = move.y;

            mouseX = look.x;
            mouseY = look.y;

            activatePressed|= activateAction.action.WasPressedThisFrame();
        }

        private void ClearInputs()
        {
            if (!clear)
            return;

            horizontalInput = 0;
            verticalInput = 0;
            mouseX = 0;
            mouseY = 0;

            activatePressed = false;
            pausePressed = false;
            clear = false;
        }

    }
}
