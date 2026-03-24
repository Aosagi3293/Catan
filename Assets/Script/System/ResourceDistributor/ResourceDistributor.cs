using UnityEngine;
using System.Collections.Generic;

public class ResourceDistributor : MonoBehaviour
{
    public static ResourceDistributor Instance;

    public List<HexTile> allHexTiles = new List<HexTile>();

    private void Awake()
    {
        // If文でInstanceがnullでない、かつInstanceが自分自身でない場合はインスタンスを破壊する
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // そうでなければInstanceに自分自身を代入する
        Instance = this;
    }

    // ダイス結果を受け取る入口
    public void Distribute(int diceNumber)
    {
        Debug.Log($"資源配布開始：{diceNumber}");

        foreach(var hex in allHexTiles)
        {
            // 出目が７なら盗賊フェーズ、そうでなければ資源配布
            if(hex.numberToken == 7)
            {
                RobberManager.Instance.OnDicedSeven();
            }
            if(hex.numberToken == diceNumber)
            {
                DistributeFromHex(hex);
            }
        }
    }

    // タイルから資源を配布する処理
    private void DistributeFromHex(HexTile hex)
    {
        Debug.Log( $"Tile {hex.tileID} 発動 " + $"{hex.resourceType}" );

        foreach(var vertex in hex.vertices)
        {
            GiveResource(vertex, hex.resourceType);
        }
    }

    // 頂点に資源を配布する処理
    private void GiveResource(Vertex v, ResourceType type)
    {
        if(!v.isOccupied) return;

        Player owner = v.owner;

        int amount = 1;

        if(v.buildingType == BuildingType.City)
            amount = 2;

        owner.AddResource(type, amount);

        Debug.Log(
            $"プレイヤー：{owner.playerID} に " +
            $"{type} +{amount}"
        );
    }
}
