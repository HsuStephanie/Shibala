using UnityEngine;
using UnityEngine.InputSystem;


namespace Shibala
{
    [DefaultExecutionOrder(-100)]
    public class PlayerInput : MonoBehaviour
    {
        public static PlayerInput instance { get; set; }
        //Move inputs
        public float horizontalInputWASD { get; private set; }
        public float verticalInputWASD { get; private set; }
        //Look inputs
        public float horizontalInputArrows { get; private set; }
        public float verticalInputArrows { get; private set; }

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

            horizontalInputWASD = move.x;
            verticalInputWASD = move.y;

            horizontalInputArrows = look.x;
            verticalInputArrows = look.y;

            activatePressed|= activateAction.action.WasPressedThisFrame();
            if (pausePressed)
            {
                Debug.Log("pause button pressed");
            }

        }

        private void ClearInputs()
        {
            if (!clear)
            return;

            horizontalInputWASD = 0;
            verticalInputWASD = 0;
        

            activatePressed = false;
            pausePressed = false;
            clear = false;
        }

    }
}
