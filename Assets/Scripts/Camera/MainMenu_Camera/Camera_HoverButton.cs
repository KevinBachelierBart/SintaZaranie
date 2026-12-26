using UnityEngine;

public class Camera_HoverButton : MonoBehaviour
{
    //[SerializeField] private Sounds_Manager m_soundManager;

    private Vector3 m_originalPosition;
    private Vector3 m_targetPosition;

    private Quaternion m_targetRotation;

    public float m_smoothSpeed = 3f;

    private void Start()
    {
        m_originalPosition = Camera.main.transform.position;
        m_targetPosition = m_originalPosition;

        m_targetRotation = Camera.main.transform.rotation;
    }

    public void MoveCamera(Transform target)
    {
        m_targetPosition = target.position;
        m_targetRotation = target.rotation;
    }

    void Update()
    {
        Transform cam = Camera.main.transform;

        cam.position = Vector3.Lerp(
            cam.position,
            m_targetPosition,
            Time.deltaTime * m_smoothSpeed
        );

        cam.rotation = Quaternion.Slerp(
            cam.rotation,
            m_targetRotation,
            Time.deltaTime * m_smoothSpeed
        );
    }
}