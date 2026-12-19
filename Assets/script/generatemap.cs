using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class MapGenerator : MonoBehaviour
{
	[System.Serializable]
	public struct PrefabMapping
	{
		public int id;
		public GameObject prefab;
	}

	[Header("JSONファイル")]
	[SerializeField] private TextAsset mapJsonFile;

	[Header("数値とプレファブの対応表")]
	[SerializeField] private List<PrefabMapping> prefabMappings;

	[Header("配置設定")]
	[SerializeField] private float tileSize = 5.0f; // 間隔を5.0に設定

	private Dictionary<int, GameObject> _prefabDict;

	private void Start()
	{
		InitializeDictionary();
		GenerateMap();
	}

	private void InitializeDictionary()
	{
		_prefabDict = new Dictionary<int, GameObject>();
		foreach(var mapping in prefabMappings)
		{
			if(!_prefabDict.ContainsKey(mapping.id) && mapping.prefab != null)
			{
				_prefabDict.Add(mapping.id, mapping.prefab);
			}
		}
	}

	public void GenerateMap()
	{
		if(mapJsonFile == null)
		{
			Debug.LogError("JSONファイルが設定されていません。");
			return;
		}

		int[][] mapData = JsonConvert.DeserializeObject<int[][]>(mapJsonFile.text);

		// 縦（行数）の中心インデックスを計算（5行なら 2.0f）
		float centerRow = (mapData.Length - 1) / 2.0f;

		for(int row = 0; row < mapData.Length; row++)
		{
			// 横（列数）の中心インデックスを計算（5列なら 2.0f）
			float centerCol = (mapData[row].Length - 1) / 2.0f;

			for(int col = 0; col < mapData[row].Length; col++)
			{
				int id = mapData[row][col];
				if(id == 0) continue;

				if(_prefabDict.TryGetValue(id, out GameObject prefab))
				{
					// 中心からのズレに tileSize(5.0f) を掛ける
					float x = (col - centerCol) * tileSize;
					float z = -(row - centerRow) * tileSize; // 上の行ほどZがプラス（奥側）になる

					Vector3 spawnPos = new Vector3(x, 1.5f, z);
					Instantiate(prefab, spawnPos, Quaternion.identity, transform);
				}
				else
				{
					Debug.LogWarning($"ID: {id} に対応するプレファブが登録されていません。");
				}
			}
		}
	}
}