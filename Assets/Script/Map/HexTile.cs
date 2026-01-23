using UnityEngine;

public class HexTile : MonoBehaviour
{
    public int tileID;  // タイルのID
    public int numberToken;  // タイルの番号
    public ResourceType resourceType;   // タイルの資源タイプ

    // タイルデータを設定するメソッド
    public void SetTileDate(int number, ResourceType type)
    {
        numberToken = number;
        resourceType = type;
    }
}
