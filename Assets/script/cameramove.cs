using UnityEngine;
using UnityEngine.InputSystem; // 追加

public class OrbitCamera : MonoBehaviour
{
	[Header("ターゲット設定")]
	public Transform target;          // 注目点となるオブジェクト
	public float distance = 5.0f;     // ターゲットからの半径（距離）

	[Header("操作設定")]
	public float sensitivity = 0.2f;  // マウス感度（New Input System用に調整）
	public bool allowVertical = true; // 上下回転を許可するか
	public float minYAngle = -20f;    // 下方向の角度制限
	public float maxYAngle = 80f;     // 上方向の角度制限

	private float currentX = 0f;      // 水平角度（Yaw）
	private float currentY = 20f;     // 垂直角度（Pitch）

	void Start()
	{
		if(target == null) return;

		Vector3 angles = transform.eulerAngles;
		currentX = angles.y;
		currentY = angles.x;
	}

	void LateUpdate()
	{
		if(target == null || Mouse.current == null) return;

		// 右クリックをホールドしている間だけ回転
		if(Mouse.current.rightButton.isPressed)
		{
			Vector2 delta = Mouse.current.delta.ReadValue();

			// 右ドラッグ(+)で左に回るようにマイナスを掛ける
			currentX += delta.x * sensitivity;

			if(allowVertical)
			{
				currentY -= delta.y * sensitivity;
				currentY = Mathf.Clamp(currentY, minYAngle, maxYAngle);
			}
		}

		// 角度から回転を作成し、ターゲットからdistance分だけ後ろに配置
		Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
		Vector3 offset = rotation * new Vector3(0, 0, -distance);

		transform.position = target.position + offset;
		transform.LookAt(target.position);
	}
}