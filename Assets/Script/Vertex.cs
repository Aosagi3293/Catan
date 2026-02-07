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
    public bool CanBuild()
    {
        if(isOccupied) return false;

        foreach(var edge in adjacentEdges)
        {
            Vertex other = edge.a == this ? edge.b : edge.a;

            if(other.isOccupied)
            return false;
        }

        return true;
    }

    // クリック判定
    private void OnMouseDown()
    {
        if (!CanBuild()) return;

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
