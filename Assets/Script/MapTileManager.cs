using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class MapTileManager : MonoBehaviour
{
    private int mapNumberToken;  // タイルの番号
    private ResourceType resourceType;   // タイルの資源タイプ

    public List<HexTile> tiles;

    // タイルの資源タイプのリスト
    List<ResourceType> tileResources = new List<ResourceType>()
    {
        ResourceType.wood,  //木材
        ResourceType.wood,
        ResourceType.wood,
        ResourceType.wood,

        ResourceType.brick, // レンガ
        ResourceType.brick,
        ResourceType.brick,

        ResourceType.sheep, // 羊
        ResourceType.sheep,
        ResourceType.sheep,
        ResourceType.sheep,

        ResourceType.wheat, // 小麦
        ResourceType.wheat,
        ResourceType.wheat,
        ResourceType.wheat,

        ResourceType.ore,   // 鉱石
        ResourceType.ore,
        ResourceType.ore,
    };

    // タイルの番号のリスト
    List<int> numberToken = new List<int>()
    {
        2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12
    };

    private void Awake()
    {
        tiles = GetComponentsInChildren<HexTile>().ToList();
    }

    private void Start()
    {
        ListShuffle();  // リストをシャッフル
        AddTileDate();  // タイルデータを追加
    }

    // リストをシャッフルするメソッド
    private void ListShuffle()
    {
        tileResources = tileResources.OrderBy(a => Guid.NewGuid()).ToList();    // リソースリストをシャッフル
        numberToken = numberToken.OrderBy(a => Guid.NewGuid()).ToList();    // タイル番号リストをシャッフル
    }

    // タイルデータを追加するメソッド
    private void AddTileDate()
    {
        for(int i = 0; i <= tileResources.Count; i++)
        {
            if(i == tileResources.Count)
            {
                tiles[i].tileID = i; // タイルIDを設定
                tiles[i].numberToken = 7; // 砂漠タイル
                tiles[i].resourceType = ResourceType.none;   // 砂漠タイル
            }
            else
            {
                tiles[i].tileID = i; // タイルIDを設定
                tiles[i].numberToken = numberToken[i]; // タイルに番号を割り当て
                tiles[i].resourceType = tileResources[i];   // タイルに資源タイプを割り当て
            }

            tiles[i].SetTileDate(tiles[i].numberToken,  tiles[i].resourceType);

            Debug.Log($"タイル{i + 1} : 資源タイプ = {resourceType}, タイル番号 = {numberToken}");
        }
    }
}
