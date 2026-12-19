using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private Camera m_Camera;
    public Transform targetDice;
    public float offsetToCamera = 1.2f;

    void Start()
    {
        m_Camera = Camera.main;
    }

    void LateUpdate()
    {
        if (m_Camera == null) return;

       
        Vector3 lookDir = m_Camera.transform.forward;
        lookDir.y = 0f; 
        if (lookDir != Vector3.zero)
        {
            transform.forward = lookDir;
        }

       
        if (targetDice != null)
        {
            Vector3 dirToCamera = (m_Camera.transform.position - targetDice.position).normalized;
            transform.position = targetDice.position + dirToCamera * offsetToCamera;
        }
    }
}