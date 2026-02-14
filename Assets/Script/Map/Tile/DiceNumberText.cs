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
    }
}
