using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class generatermap : MonoBehaviour
{
	[Header("JSONファイル")]
	[SerializeField] private TextAsset[] mapJsonFiles;

	[Header("配置するサイコロのプレファブ")]
	[SerializeField] private saikoromove dicePrefab;

	[Header("サイコロに渡す")]
	[SerializeField] private Transform stageRoot;
	[SerializeField] private NewMonoBehaviourScript arrowUI;

	[Header("サイコロの配置の読み込み")]
	[SerializeField] private float tileSize = 5.0f;

	// 現在シーン上にあるサイコロを管理するリスト
	private List<saikoromove> _activeDice = new List<saikoromove>();
	private int _currentMapIndex = 0;
	private bool _isStageActive = false;

	private void Start()
	{
		// 最初は0番目（stage1.json）を読み込む
		LoadMap(0);
	}

	private void Update()
	{
		if(!_isStageActive) return;

		// Destroyされて消えた（nullになった）サイコロをリストから除外
		_activeDice.RemoveAll(dice => dice == null);

		// サイコロがシーン上からすべて無くなったら次のステージへ
		if(_activeDice.Count == 0)
		{
			_isStageActive = false;
			LoadNextMap();
		}
	}

	public void LoadMap(int index)
	{
		if(mapJsonFiles == null || mapJsonFiles.Length == 0)
		{
			Debug.LogError("JSONファイルが1つも設定されていません。");
			return;
		}

		if(index < 0 || index >= mapJsonFiles.Length)
		{
			Debug.Log("全ステージクリア！");
			return;
		}

		_currentMapIndex = index;
		GenerateMap(mapJsonFiles[_currentMapIndex]);
	}

	public void LoadNextMap()
	{
		int nextIndex = _currentMapIndex + 1;

		if(nextIndex < mapJsonFiles.Length)
		{
			LoadMap(nextIndex);
		}
		else
		{
			// 全ステージ終了時の処理（最初に戻したい場合は LoadMap(0); に書き換え）
			Debug.Log("全ステージクリア！");
		}
	}

	public void GenerateMap(TextAsset targetJson)
	{
		if(targetJson == null || dicePrefab == null)
		{
			Debug.LogError("JSONファイルまたはプレファブが設定されていません。");
			return;
		}

		ClearMap();

		int[][] mapData = JsonConvert.DeserializeObject<int[][]>(targetJson.text);
		float centerRow = (mapData.Length - 1) / 2.0f;

		for(int row = 0; row < mapData.Length; row++)
		{
			float centerCol = (mapData[row].Length - 1) / 2.0f;

			for(int col = 0; col < mapData[row].Length; col++)
			{
				int id = mapData[row][col];
				if(id == 0) continue;

				float x = (col - centerCol) * tileSize;
				float z = -(row - centerRow) * tileSize;
				Vector3 spawnPos = new Vector3(x, 1.5f, z);

				saikoromove spawnedDice = Instantiate(dicePrefab, spawnPos, Quaternion.identity, transform);
				spawnedDice.Setup(id, stageRoot, arrowUI);

				// 生成したサイコロを監視リストに追加
				_activeDice.Add(spawnedDice);
			}
		}

		// 1つ以上生成されたらクリア判定（監視）をオンにする
		_isStageActive = _activeDice.Count > 0;
	}
    public void ReloadStage()
    {

        LoadMap(_currentMapIndex);
    }
    public void ClearMap()
	{
		_isStageActive = false;
		_activeDice.Clear();

		for(int i = transform.childCount - 1; i >= 0; i--)
		{
			Destroy(transform.GetChild(i).gameObject);
		}
	}
}