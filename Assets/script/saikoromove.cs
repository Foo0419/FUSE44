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

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {






    }
    public float moveDistance = 5.0f;

  
    public Transform stageRoot;
    public NewMonoBehaviourScript arrowUI; // 矢印のCanvasを入れる枠

    public DiceBoardManager boardManager;


    public AudioSource audioSource; // サイコロ（または共通のSEオブジェクト）のAudioSource
    public AudioClip rollSE;        // サイコロを転がす音


    // 転がる音を鳴らす関数
    private void PlayRollSE()
    {
        if (audioSource != null && rollSE != null)
        {
            audioSource.PlayOneShot(rollSE);
        }
    }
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

        // ② 移動先に別のサイコロがいないかチェック（当たり判定）
        saikoromove[] allDice = FindObjectsByType<saikoromove>();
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
             transform.up,      // 初期状態で上の面(1)
            -transform.up,      // 初期状態で下の面(6)
             transform.forward, // 初期状態で奥(Z+) → 5
            -transform.forward, // 初期状態で手前(Z-) → 2
             transform.right,   // 初期状態で右(X+) → 3
            -transform.right    // 初期状態で左(X-) → 4
        };
        int[] values = { 1, 6, 5, 2, 3, 4 };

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
            case 2: return Quaternion.Euler(90, 0, 0);    // 手前(Z-)を上に起こす
            case 5: return Quaternion.Euler(-90, 0, 0);   // 奥(Z+)を上に起こす
            case 3: return Quaternion.Euler(0, 0, 90);    // 右(X+)を上に起こす
            case 4: return Quaternion.Euler(0, 0, -90);   // 左(X-)を上に起こす
            default: return Quaternion.identity;
        }
    }
    // 回転の微小なズレを消して90度単位にピタッと揃える
    void SnapRotationTo90()
    {
        Vector3 e = transform.eulerAngles;
        e.x = Mathf.Round(e.x / 90f) * 90f;
        e.y = Mathf.Round(e.y / 90f) * 90f;
        e.z = Mathf.Round(e.z / 90f) * 90f;
        transform.rotation = Quaternion.Euler(e);
    }

    public void MoveLeft()
    {
        if (!CanMove(Vector3.left)) return;
        PlayRollSE();
        transform.position += Vector3.left * moveDistance;
        transform.Rotate(0, 0, 90, Space.World);   // ★ -90 → 90
        SnapRotationTo90();
        if (arrowUI != null) arrowUI.Hide();
        Debug.Log("左移動 / 出目: " + GetTopValue() + " / 角度: " + transform.eulerAngles);
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }

    public void Moveright()
    {
        if (!CanMove(Vector3.right)) return;
        PlayRollSE();
        transform.position += Vector3.right * moveDistance;
        transform.Rotate(0, 0, -90, Space.World);  // ★ 90 → -90
        SnapRotationTo90();
        if (arrowUI != null) arrowUI.Hide();
        Debug.Log("右移動 / 出目: " + GetTopValue() + " / 角度: " + transform.eulerAngles);
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }

    public void Moveforward()
    {
        if (!CanMove(Vector3.forward)) return;
        PlayRollSE();
        transform.position += Vector3.forward * moveDistance;
        transform.Rotate(90, 0, 0, Space.World);
        SnapRotationTo90();
        if (arrowUI != null) arrowUI.Hide();
        Debug.Log("上移動 / 出目: " + GetTopValue() + " / 角度: " + transform.eulerAngles);
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }

    public void Moveback()
    {
        if (!CanMove(Vector3.back)) return;
        PlayRollSE();
        transform.position += Vector3.back * moveDistance;
        transform.Rotate(-90, 0, 0, Space.World);
        SnapRotationTo90();
        if (arrowUI != null) arrowUI.Hide();
        Debug.Log("下移動 / 出目: " + GetTopValue() + " / 角度: " + transform.eulerAngles);
        if (boardManager != null) boardManager.CheckAdjacentAndSum();
    }
}
