using UnityEngine;

// 各プレーヤーのIDを表すクラス
public class Player : MonoBehaviour
{
    public int playerID;    // プレイヤーのID
    public PlayerResourceManager resource;  // プレイヤーの資源管理クラス

    public string playerName;
    public Color playerColor;
    public int victoryPoints = 0;

    public int settlementCount = 0;

    // 資源を追加するメソッド
    public void AddResource(ResourceType type, int amount)
    {
        if(!IsTurn()) return;   // 自分のターンでなければ処理しない

        resource.Add(type, amount); // 資源を追加
    }

    // 自分のターンかどうかを鑑定するメソッド
    private bool IsTurn()
    {
        return TurnManager.Instance.currentPlayerIndex == playerID;
    }

    // 資源を削除するメソッド
    public bool RemoveResource(ResourceType type, int amount)
    {
        return resource.Remove(type, amount);   // 資源を削除
    }
}
