using UnityEngine;
using System.Collections.Generic;

public class BuildPoint : MonoBehaviour
{
    public bool isOccupied; // 建築状態
    public Player owner;    // 所有者プレイヤー
    public List<BuildPoint> neighbors;  // 隣接する建築ポイントのリスト
}
