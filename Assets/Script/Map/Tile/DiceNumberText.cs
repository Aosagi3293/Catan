using UnityEngine;
using TMPro;

public class DiceNumberText : MonoBehaviour
{
    public TextMeshPro text;
    public HexTile tile;

    private void Start()
    {
        // テキストの座標を調整
        this.gameObject.transform.position += Vector3.up * 0.2f;

        // テキストの角度を調整
        this.gameObject.transform.Rotate(90f, -30f, 0);

        // テキストをダイス番号に入力
        text.text = tile.numberToken.ToString();

        // 6・8は赤色に変更
        if(tile.numberToken == 6 || tile.numberToken == 8)
        text.color = new Color(0.55f, 0.0f, 0.0f, 1f);
    }
}
