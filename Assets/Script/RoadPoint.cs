using UnityEngine;

public class RoadPoint : MonoBehaviour
{
    public bool isOccupied; // 道路状態
    public Player owner;    // 所持者プレイヤー
    public BuildPoint PointA;   // 道路の一端の建築ポイント
    public BuildPoint PointB;   // 道路のもう一端の建築ポイント
}
