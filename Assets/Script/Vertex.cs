using UnityEngine;
using System.Collections.Generic;

public class Vertex : MonoBehaviour
{
    public int vertexID;
    public Vector3 position;

    public List<HexTile> adjacentTiles = new List<HexTile>();
    public List<Edge> adjacentEdges = new List<Edge>();
    public int ownerPlayerID = -1;  // -1 = 未建築

    /*
    public bool isOccupied; // 建築状態
    public Player owner;    // 所有者プレイヤー
    public List<Vertex> neighbors;  // 隣接する建築ポイントのリスト
    */
}
