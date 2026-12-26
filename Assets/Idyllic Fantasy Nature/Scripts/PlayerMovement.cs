
using UnityEngine;
using UnityEngine.InputSystem;

namespace IdyllicFantasyNature
{
    public class PlayerMovement : MonoBehaviour
    {
        [Header("INPUT SYSTEM")]
        [SerializeField] private InputActionAsset m_inputAction;
        private InputAction m_move;
        private InputAction m_jump;
        private InputAction m_run;

        [Header("COMPONENTS")]
        private CharacterController characterController;

        [Header("MOVEMENT DESIGN")]
        [Range(1f, 20f)]
        [SerializeField] private float _movementSpeed;

        [Tooltip("Run multiplier of the movement speed")]
        [Range(1f, 20f)]
        [SerializeField] private float _runMultiplier;

        [SerializeField] private float _gravity = -9.81f;

        [Range(1f, 20f)]
        [SerializeField] private float _jumpHeight;

        private Vector3 _controllerVelocity;
        private Vector2 m_moveAmt;

        void Start()
        {
            // INPUTS
            m_move = m_inputAction.FindAction("Move");
            m_jump = m_inputAction.FindAction("Jump");
            //m_run = m_inputAction.FindAction("Run");

            // CHARACTER CONTROLLER
            characterController = GetComponent<CharacterController>();
        }

        void Update()
        {
            Moving();
            Gravity();
            //Jumping();
        }

        void Moving()
        {
            // GET MOVEMENT INPUT
            m_moveAmt = m_move.ReadValue<Vector2>();

            // MOVEMENT DIRECTION
            Vector3 movement = transform.right * m_moveAmt.x
                             + transform.forward * m_moveAmt.y;

            // RUN
            float currentSpeed = _movementSpeed;

            //if (m_run.IsPressed())
            //{
            //    currentSpeed *= _runMultiplier;
            //}

            // APPLY MOVEMENT
            characterController.Move(movement * currentSpeed * Time.deltaTime);
        }

        void Gravity()
        {
            // STOP Y VELOCITY WHEN GROUNDED
            if (characterController.isGrounded && _controllerVelocity.y < 0)
            {
                _controllerVelocity.y = 0f;
            }

            // APPLY GRAVITY
            _controllerVelocity.y += _gravity * Time.deltaTime;

            // APPLY VERTICAL MOVEMENT
            characterController.Move(_controllerVelocity * Time.deltaTime);
        }

        //void Jumping()
        //{
        //    // JUMP ONLY WHEN GROUNDED
        //    if (m_jump.WasPressedThisFrame() && characterController.isGrounded)
        //    {
        //        _controllerVelocity.y = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        //    }
        //}
    }
}
