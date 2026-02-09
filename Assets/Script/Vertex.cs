using UnityEngine;
using System.Collections.Generic;

public class Vertex : MonoBehaviour
{
    public int vertexID;
    public Vector3 position;

    public List<HexTile> adjacentTiles = new List<HexTile>();
    public List<Edge> adjacentEdges = new List<Edge>();

    //  建築の状態管理
    public bool isOccupied = false; // 建築状態
    public Player owner = null;    // 所有者プレイヤー
    public BuildingType buildingType = BuildingType.None;   // 現在の建築状態

    // 建築可能判定
    public bool CanBuild(Player p)
    {
        // 既に建物があるなら建築不可
        if(isOccupied) return false;

        // 自身の道が頂点につながっていなければ建築不可
        if(!HasOwnRoad(p)) return false;

        // この頂点から繋がっている「道」を知らべる
        foreach(var edge in adjacentEdges)
        {
            // 繋がっている頂点が自身ならa自身でないならbを当てはめる
            Vertex other = edge.a == this ? edge.b : edge.a;

            // 繋がっている頂点に所有者（自身又は他のプレイヤー）がいるなら建築不可
            if(other.isOccupied) return false;
        }

        return true;
    }

    private bool HasOwnRoad(Player p)
    {
        // この地点に集まっている「道」を1本ずつ取り出す
        foreach(var edge in adjacentEdges)
        {
            // その道の持ち主がプレイヤーp（自分）であれば、繋がっていると判断(true)
            if(edge.owner == p) return true;
        }

        return false;
    }

    // クリック判定
    private void OnMouseDown()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();
        if (!CanBuild(current)) return;

        BuildSettlement();
    }

    // 家建築
    private void BuildSettlement()
    {
        isOccupied = true;
        buildingType = BuildingType.Settlement;

        owner = TurnManager.Instance.GetCurrentPlayer();

        GameObject house = 
            Instantiate(PrefabManager.Instance.housePrefab, transform.position, Quaternion.identity);

        house.GetComponent<Renderer>().material.color = owner.playerColor;

        owner.victoryPoints +=1;

        house.transform.SetParent(transform);
    }
}

public enum BuildingType
{
    None,   // 未建築
    Settlement, // 家
    City    // 街
}
