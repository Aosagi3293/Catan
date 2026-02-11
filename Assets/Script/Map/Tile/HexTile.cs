using UnityEngine;
using System.Collections.Generic;

public class HexTile : MonoBehaviour
{
    public int tileID;  // タイルのID
    public ResourceType resourceType;   // タイルの資源タイプ
    public int numberToken;  // タイルの番号

    public List<Vertex> vertices = new List<Vertex>();    // タイルに隣接する建築ポイントのリスト

    public float Radius = 1f;

    public void Initialize(int id, float radius)
    {
        tileID = id;
        Radius = radius;
    }

    // タイルデータを設定するメソッド
    public void SetTileDate(int number, ResourceType type)
    {
        numberToken = number;
        resourceType = type;
    }
}
