using UnityEngine;
using System.Collections.Generic;

// プレイヤーの管理クラス
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance;   // シングルトンの実装

    [SerializeField] GameObject playerPrefab;
    public List<Player> players = new List<Player>();

    public int playerCount = 4;  // プレイヤーの最大数

    // シングルトンの実装
    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CreatePlayers();
    }

    // プレイヤーを生成するメソッド
    private void CreatePlayers()
    {
        for(int i = 0; i < playerCount; i++)
        {
            GameObject obj = Instantiate(playerPrefab); // プレイヤーのプレハブを生成
            Player p = obj.GetComponent<Player>();  // playerコンポーネントを取得

            p.playerID = i; // プレイヤーのID設定
            players.Add(p); // プレイヤーのリストに追加
        }
    }
}
