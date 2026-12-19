using UnityEngine;
using UnityEngine.InputSystem;

public class saikoromove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (boardManager == null)
            boardManager = FindAnyObjectByType<DiceBoardManager>();

        if (arrowUI == null)
            arrowUI = FindAnyObjectByType<NewMonoBehaviourScript>();
    }

    // Update is called once per frame
    void Update()
    {






    }
    public float moveDistance = 5.0f;

  
    public Transform stageRoot;
    public NewMonoBehaviourScript arrowUI; // 矢印のCanvasを入れる枠

    public DiceBoardManager boardManager;
    bool CanMove(Vector3 dir)
    {
        Vector3 nextPos = transform.position + dir * moveDistance;

        // ① ステージの範囲内チェック（今まで通り）
        if (stageRoot != null && stageRoot.childCount > 0)
        {
            Vector3 firstPos = stageRoot.GetChild(0).position;
            float minX = firstPos.x;
            float maxX = firstPos.x;
            float minZ = firstPos.z;
            float maxZ = firstPos.z;

            for (int i = 1; i < stageRoot.childCount; i++)
            {
                Vector3 p = stageRoot.GetChild(i).position;
                if (p.x < minX) minX = p.x;
                if (p.x > maxX) maxX = p.x;
                if (p.z < minZ) minZ = p.z;
                if (p.z > maxZ) maxZ = p.z;
            }

            if (nextPos.x < minX - 0.5f || nextPos.x > maxX + 0.5f) return false;
            if (nextPos.z < minZ - 0.5f || nextPos.z > maxZ + 0.5f) return false;
        }

        // ② ★追加：移動先に別のサイコロがいないかチェック（当たり判定）
        saikoromove[] allDice = FindObjectsByType<saikoromove>(FindObjectsSortMode.None);
        foreach (var other in allDice)
        {
            if (other == this) continue; // 自分自身はスキップ

            float dx = Mathf.Abs(nextPos.x - other.transform.position.x);
            float dz = Mathf.Abs(nextPos.z - other.transform.position.z);

            // XとZの両方が 0.5f 未満なら「同じマスに別のサイコロがいる」と判定
            if (dx < 0.5f && dz < 0.5f)
            {
                return false; // 移動させない！
            }
        }

        return true;
    }

    public void Setup(int targetValue, Transform stage, NewMonoBehaviourScript ui)
	{
		// JSONの数値に合わせて回転を適用
		transform.rotation = GetRotationForValue(targetValue);

		// プレファブにはシーン上のオブジェクトを直接入れられないため、ここで受け取る
		stageRoot = stage;
		arrowUI = ui;
	}

	// サイコロをクリックした時に呼ぶ（Event Trigger の Pointer Click に繋ぐ）
	public void OnDiceClicked()
    {
        if (arrowUI != null)
        {
            arrowUI.ShowAtDice(
                transform,
                CanMove(Vector3.left),
                CanMove(Vector3.right),
                CanMove(Vector3.forward),
                CanMove(Vector3.back)
            );
        }
    }
    public int GetTopValue()
    {
        
        Vector3[] dirs = {
             transform.up,      // 初期状態で上の面(0,0,0)
            -transform.up,      // 初期状態で下の面(180,0,0)
             transform.forward, // 初期状態で奥(前)の面(-90,0,0)
            -transform.forward, // 初期状態で手前(後)の面(90,00)
             transform.right,   // 初期状態で右の面(0,0,90)
            -transform.right    // 初期状態で左の面(0,0,-90)
        };
        int[] values = { 1, 6, 5, 2, 3, 4 }; // ↑のdirsと順番を対応させる

        int topValue = 1;
        float maxDot = -1f;

        for (int i = 0; i < dirs.Length; i++)
        {
            float dot = Vector3.Dot(dirs[i], Vector3.up);
            if (dot > maxDot)
            {
                maxDot = dot;
                topValue = values[i];
            }
        }
        return topValue;
    }

    public Quaternion GetRotationForValue(int targetValue)
    {
        switch (targetValue)
        {
            case 1: return Quaternion.Euler(0, 0, 0);     // 上を向いたまま
            case 6: return Quaternion.Euler(180, 0, 0);   // ひっくり返す
            case 2: return Quaternion.Euler(-90, 0, 0);   // 前(Z+)を上に起こす
            case 5: return Quaternion.Euler(90, 0, 0);    // 後(Z-)を上に起こす
            case 3: return Quaternion.Euler(0, 0, 90);    // 右(X+)を上に起こす
            case 4: return Quaternion.Euler(0, 0, -90);   // 左(X-)を上に起こす
            default: return Quaternion.identity;
        }
    }
    public void MoveLeft()
    {
        if (!CanMove(Vector3.left)) return;
        transform.position += Vector3.left * moveDistance;
        transform.Rotate(0, 0, -90, Space.World);
        if (arrowUI != null)
        {
            arrowUI.Hide();
        }
        // 出目と角度（オイラー角）をコンソールに表示する例
        Debug.Log("今の出目: " + GetTopValue() + " / 角度: " + transform.eulerAngles);
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }

    public void Moveright()
    {
        if (!CanMove(Vector3.right)) return;
        transform.position += Vector3.right * moveDistance;
        transform.Rotate(0, 0, 90, Space.World);
        if (arrowUI != null) arrowUI.Hide();
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }

    public void Moveforward()
    {
        if (!CanMove(Vector3.forward)) return;
        transform.position += Vector3.forward * moveDistance;
        transform.Rotate(90, 0, 0, Space.World);
        if (arrowUI != null) arrowUI.Hide();
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }

    public void Moveback()
    {
        if (!CanMove(Vector3.back)) return;
        transform.position += Vector3.back * moveDistance;
        transform.Rotate(-90, 0, 0, Space.World);
        if (arrowUI != null) arrowUI.Hide();
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }
}
