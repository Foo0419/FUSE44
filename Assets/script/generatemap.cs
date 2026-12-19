using UnityEngine;
using Newtonsoft.Json;

public class generatemap : MonoBehaviour
{
	[Header("JSONファイル（複数登録可能）")]
	[SerializeField] private TextAsset[] mapJsonFiles;

	[Header("配置するサイコロのプレファブ")]
	[SerializeField] private saikoromove dicePrefab;

	[Header("生成したサイコロに渡す参照")]
	[SerializeField] private Transform stageRoot;
	[SerializeField] private NewMonoBehaviourScript arrowUI;

	[Header("配置設定")]
	[SerializeField] private float tileSize = 5.0f;

	private int _currentMapIndex = 0;

	private void Start()
	{
		LoadMap(0);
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
			Debug.LogWarning($"指定された番号({index})は範囲外です。");
			return;
		}

		_currentMapIndex = index;
		GenerateMap(mapJsonFiles[_currentMapIndex]);
	}

	public void LoadNextMap()
	{
		int nextIndex = (_currentMapIndex + 1) % mapJsonFiles.Length;
		LoadMap(nextIndex);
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

				// サイコロを生成し、回転（出目）と参照をセットする
				saikoromove spawnedDice = Instantiate(dicePrefab, spawnPos, Quaternion.identity, transform);
				spawnedDice.Setup(id, stageRoot, arrowUI);
			}
		}
	}
    public void ReloadStage()
    {

        LoadMap(_currentMapIndex);
    }
    public void ClearMap()
	{
		for(int i = transform.childCount - 1; i >= 0; i--)
		{
			Destroy(transform.GetChild(i).gameObject);
		}
	}
}