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

        // 1. カメラの方向を向くけど、上下の傾き（X軸の回転）は無視して真っ直ぐ立てる
        Vector3 lookDir = m_Camera.transform.forward;
        lookDir.y = 0f; // ← これが傾きを消すポイント！
        if (lookDir != Vector3.zero)
        {
            transform.forward = lookDir;
        }

        // 2. サイコロからカメラ方向へ少しだけ手前にずらす
        if (targetDice != null)
        {
            Vector3 dirToCamera = (m_Camera.transform.position - targetDice.position).normalized;
            transform.position = targetDice.position + dirToCamera * offsetToCamera;
        }
    }
}