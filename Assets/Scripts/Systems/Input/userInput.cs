using UnityEngine;
using UnityEngine.InputSystem;

namespace Player.Input
{
    public class userInput : MonoBehaviour
    {
        public static userInput instance;
        public InputActionAsset inputSystem;
        public Vector2 moveInput;
        public Vector2 lookInput;
        public bool attackLeftInput;
        public bool attackRightInput;
        public bool interactInput;
        public bool jumpInput;
        public bool dashInput;
        public bool skillLeftInput;
        public bool skillRightInput;

        private InputAction _moveAction;
        private InputAction _lookAction;
        private InputAction _attackLeftAction;
        private InputAction _attackRightAction;
        private InputAction _interactAction;
        private InputAction _jumpAction;
        private InputAction _dashAction;
        private InputAction _skillLeftAction;
        private InputAction _skillRightAction;


        public void Awake()
        {
            instance = this;
            var playerInput = inputSystem.FindActionMap("Player");
            var uiInput = inputSystem.FindActionMap("UI");
            setupInputSystem(playerInput);
        }
        public void Update() => updateInputSystem();
        public void setupInputSystem(InputActionMap player)
        {
            _moveAction = player.FindAction("Move");
            _lookAction = player.FindAction("Look");
            _attackLeftAction = player.FindAction("AttackLeft");
            _attackRightAction = player.FindAction("AttackRight");
            _interactAction = player.FindAction("Interact");
            _jumpAction = player.FindAction("Jump");
            _dashAction = player.FindAction("Dash");
            _skillLeftAction = player.FindAction("SkillLeft");
            _skillRightAction = player.FindAction("SkillRight");
        }
        public void updateInputSystem()
        {
            moveInput = _moveAction.ReadValue<Vector2>();
            lookInput = _lookAction.ReadValue<Vector2>();
            attackLeftInput = _attackLeftAction.WasPressedThisFrame();
            attackRightInput = _attackRightAction.WasPressedThisFrame();
            interactInput = _interactAction.WasReleasedThisFrame();
            jumpInput = _jumpAction.WasReleasedThisFrame();
            dashInput = _dashAction.WasPressedThisFrame();
            skillLeftInput = _skillLeftAction.WasPressedThisFrame();
            skillRightInput = _skillRightAction.WasPressedThisFrame();
        }
        private void OnEnable() => inputSystem.Enable();
        private void OnDisable() => inputSystem.Disable();
    }
}

