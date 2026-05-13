using UnityEngine;
using System.Collections.Generic;

// 各プレーヤーのIDを表すクラス
public class Player : MonoBehaviour
{
    public int playerID;    // プレイヤーのID
    public PlayerResourceManager resource;  // プレイヤーの資源管理クラス

    public string playerName;
    public Material playerColor;
    public int victoryPoints = 0;

    public int settlementCount = 0;

    public List<DevCardData> devCards = new List<DevCardData>();    // 発展カードリスト

    public List<DevCardData> usedThisTurn = new List<DevCardData>();    // 使用制限カードリスト

    // 資源を追加するメソッド
    public void AddResource(ResourceType type, int amount)
    {
        resource.Add(type, amount); // 資源を追加
    }

    // 資源を削除するメソッド
    public bool RemoveResource(ResourceType type, int amount)
    {
        return resource.Remove(type, amount);   // 資源を削除
    }

    // 自分のターンかどうかを鑑定するメソッド
    private bool IsTurn()
    {
        return TurnManager.Instance.currentPlayerIndex == playerID;
    }
}
