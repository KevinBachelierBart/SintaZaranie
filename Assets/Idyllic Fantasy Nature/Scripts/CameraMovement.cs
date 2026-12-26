
using UnityEngine;
using UnityEngine.InputSystem;

namespace IdyllicFantasyNature
{
    public class CameraMovement : MonoBehaviour
    {
        [Header("INPUT SYSTEM")]
        [SerializeField] private InputActionAsset m_inputAction;
        private InputAction m_look;

        [Header("CAMERA DESIGN")]
        [Range(1f, 10f)]
        [Tooltip("Speed of the camera movement")]
        [SerializeField] private float _mouseSensity = 1f;

        // Mouse rotation
        private float _xRotation;
        private float _yRotation;

        [Tooltip("The parent of this object")]
        [SerializeField] private Transform _controller;

        // Start is called before the first frame update
        private void Start()
        {
            // INPUTS
            m_look = m_inputAction.FindAction("Look");

            // Locks cursor and makes it invisible
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Update is called once per frame
        void Update()
        {
            // Get mouse input
            Vector2 lookInput = m_look.ReadValue<Vector2>();

            float mouseX = lookInput.x * _mouseSensity;
            float mouseY = lookInput.y * _mouseSensity;

            _yRotation += mouseX;
            _xRotation -= mouseY;

            // Limits camera rotation
            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

            // Rotates camera on the y- and x-axis
            transform.rotation = Quaternion.Euler(_xRotation, _yRotation, 0f);

            // Rotates the controller on the y-axis
            _controller.rotation = Quaternion.Euler(0f, _yRotation, 0f);
        }

        private void OnEnable()
        {
            m_inputAction.Enable();
        }

        private void OnDisable()
        {
            m_inputAction.Disable();
        }
    }
}
