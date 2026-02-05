using UnityEngine;

[System.Serializable]
public class Edge
{
    public Vertex a;
    public Vertex b;

    public Vector3 Center => (a.transform.position + b.transform.position) / 2f;

    /*
    public int edgeID;
    public Vertex a;
    public Vertex b;

    public int ownerPlayerID = -1;  // -1 = 未建築

    public bool isOccupied; // 道路状態
    public Player owner;    // 所持者プレイヤー
    public Vertex PointA;   // 道路の一端の建築ポイント
    public Vertex PointB;   // 道路のもう一端の建築ポイント
    */
}