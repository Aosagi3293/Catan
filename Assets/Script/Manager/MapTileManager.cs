using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class MapTileManager : MonoBehaviour
{
    private int mapNumberToken;  // タイルの番号
    private ResourceType resourceType;   // タイルの資源タイプ

    public HexRingPlacer hexRingPlacer;

    private List<HexTile> tiles;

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

    private void Start()
    {
        ListShuffle();  // リストをシャッフル
        ApplyTileData(hexRingPlacer.tiles);  // タイルデータを追加

        // タイル情報を資源配布用Listに受け渡し
        ResourceDistributor.Instance.allHexTiles = hexRingPlacer.tiles;
    }

    // リストをシャッフルするメソッド
    private void ListShuffle()
    {
        tileResources = tileResources.OrderBy(a => Guid.NewGuid()).ToList();    // リソースリストをシャッフル
        numberToken = numberToken.OrderBy(a => Guid.NewGuid()).ToList();    // タイル番号リストをシャッフル
    }

    // タイルデータを追加するメソッド
    private void ApplyTileData(List<HexTile> tiles)
    {
        // 念のための安全チェック
        if (tiles.Count != 19)
        {
            Debug.LogError($"tiles の数が不正です: {tiles.Count}");
            return;
        }

        if (tileResources.Count != 18 || numberToken.Count != 18)
        {
            Debug.LogError("資源 or 番号トークンの数が不正です");
            return;
        }

        // 砂漠タイルの設定
        tiles[0].tileID = 0;
        tiles[0].resourceType = ResourceType.none;  // 砂漠タイル
        tiles[0].numberToken = 7;   // 砂漠タイル
        tiles[0].SetTileDate(tiles[0].numberToken, tiles[0].resourceType); // tileにアタッチ

        // 残りの資源の割り当て
        for (int i = 1; i < tiles.Count; i++)
        {
            // 0番は砂漠なので資源タイプ・タイル番号のlistを超えないよう調整
            int dataIndex = i - 1;

            tiles[i].tileID = i;    // タイルのID番号設定
            tiles[i].resourceType = tileResources[dataIndex];   // 資源タイプの設定
            tiles[i].numberToken = numberToken[dataIndex];  // 対応したさいころの出目を設定

            tiles[i].SetTileDate(tiles[i].numberToken, tiles[i].resourceType);  // tileにアタッチ
        }
    }
}
