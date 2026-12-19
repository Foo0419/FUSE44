using System.Collections.Generic;
using UnityEngine;

public class DiceBoardManager : MonoBehaviour
{
    public float cellSize = 5.0f;
    public AudioSource audioSource; // GameManagerに付けたAudioSource
    public AudioClip clearSE;       // 7で消えるときの音

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // サイコロが1回移動し終わった直後に呼ぶ
    public void CheckAdjacentAndSum()
    {
        // シーン上の生きているサイコロを全部取得
        saikoromove[] allDice = FindObjectsByType<saikoromove>();
        HashSet<saikoromove> visited = new HashSet<saikoromove>();
        int remainCount = allDice.Length;
        foreach (var startDice in allDice)
        {
            if (visited.Contains(startDice)) continue;

            // 上下左右で繋がっているサイコロをまとめる（BFS）
            List<saikoromove> group = new List<saikoromove>();
            Queue<saikoromove> queue = new Queue<saikoromove>();

            queue.Enqueue(startDice);
            visited.Add(startDice);

            while (queue.Count > 0)
            {
                saikoromove current = queue.Dequeue();
                group.Add(current);

                foreach (var other in allDice)
                {
                    if (visited.Contains(other)) continue;

                    // 隣のマス（上下左右で距離がちょうど cellSize）かチェック
                    float dx = Mathf.Abs(current.transform.position.x - other.transform.position.x);
                    float dz = Mathf.Abs(current.transform.position.z - other.transform.position.z);

                    bool isAdjacent =
                        (Mathf.Abs(dx - cellSize) < 0.5f && dz < 0.5f) ||
                        (Mathf.Abs(dz - cellSize) < 0.5f && dx < 0.5f);

                    if (isAdjacent)
                    {
                        visited.Add(other);
                        queue.Enqueue(other);
                    }
                }
            }

            // 2個以上繋がっていたら合計を計算
            if (group.Count >= 2)
            {
                int sum = 0;
                foreach (var d in group)
                {
                    sum += d.GetTopValue(); // 先ほど作った「上の出目を返す関数」
                }

                Debug.Log($"連結数: {group.Count} / 合計: {sum}");

                if (sum == 7)
                {
                    Debug.Log("ぴったり7！消去します！");
                    if (audioSource != null && clearSE != null)
                    {
                        audioSource.PlayOneShot(clearSE);
                    }
                    foreach (var d in group)
                    {
                        Destroy(d.gameObject);
                    }
                    remainCount -= group.Count;
                }
                else if (sum >= 8)
                {
                    Debug.Log("8以上！オーバー（残ります）");
                }
            }
        }
        Debug.Log($"[チェック] 最初の数: {allDice.Length} / 消した後の残り: {remainCount}");
        if (remainCount == 1)
        {
            generatermap generator = GetComponent<generatermap>();
            if (generator != null)
            {
                generator.ReloadStage();
            }
        }
    }
}
