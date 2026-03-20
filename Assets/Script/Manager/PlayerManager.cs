using UnityEngine;
using System.Collections.Generic;

// プレイヤーの管理クラス
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance {get; private set;}   // シングルトンの実装

    [SerializeField] GameObject playerPrefab;
    public List<Player> players = new List<Player>();

    public int playerCount = 4;  // プレイヤーの最大数

    [SerializeField] private Material[] playerColor = new Material[4];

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

            // プレイヤーカラーの設定
            switch(i)
            {
                case 0: p.playerColor = playerColor[0]; break;
                case 1: p.playerColor = playerColor[1]; break;
                case 2: p.playerColor = playerColor[2]; break;
                case 3: p.playerColor = playerColor[3]; break;
            }

            players.Add(p); // プレイヤーのリストに追加
        }
    }
}
