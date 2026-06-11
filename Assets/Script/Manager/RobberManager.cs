using UnityEngine;
using System.Collections.Generic;

public class RobberManager : MonoBehaviour
{
    public static RobberManager Instance { get; private set; }

    public bool isRobberPhase = false;  // 盗賊フェーズ（盗賊の移動が可能か）のフラグ
    public HexTile currentTile;

    [Space(20), Header("入力項目")]
    [Header("盗賊オブジェクト")] public GameObject robberObject; // 盗賊のオブジェクト
    private GameObject robberInstance;

    private void Awake()
    {
        // If文でInstanceがnullでない、かつInstanceが自分自身でない場合はインスタンスを破壊する
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // そうでなければInstanceに自分自身を代入する
        Instance = this;
    }

    // 盗賊オブジェクトの初期配置設定
    public void SetupRobber()
    {
        if(currentTile != null && robberObject != null)
        {
            robberInstance = Instantiate(robberObject);
            robberInstance.transform.position = currentTile.transform.position + Vector3.up * 0.17f;   // 7番タイルに配置
            robberInstance.GetComponent<Renderer>().material.color = Color.white;    // 盗賊の色を白に設定
        }
    }

    // 出目が７なら飛び出し
    public void OnDicedSeven()
    {
        // イベントターンに移行
        TurnManager.Instance.ChangeState(TurnState.Event);

        Debug.Log("盗賊フェーズ開始");

        isRobberPhase = true;

        DiscardResources();
    }

    // 盗賊フェーズの処理
    private void DiscardResources()
    {
        // 全プレイヤーの手札チェック
        foreach(var player in PlayerManager.Instance.players)
        {
            // 手札チェック
            int total = GetTotalResource(player);

            if(total >= 8)  // 8枚以上なら半分捨てる
            {
                int discardAmount = total / 2;

                // プレイヤーに資源を選択させて捨てる処理
                DiscardRandom(player, discardAmount);
            }
        }

        // UI更新
        ResourcesText.Instance.UiUpdate();
    }

    // 手札枚数を取得
    int GetTotalResource(Player player)
    {
        int total = 0;

        foreach(var kv in player.resource.resources)
        {
            total += kv.Value;
        }

        return total;
    }

    // 手札の半分をランダムに資源を捨てる処理
    private void DiscardRandom(Player p, int amount)
    {
        for(int i = 0; i < amount; i++)
        {
            // ランダムに資源を選択
            ResourceType randomType = (ResourceType)Random.Range(0, System.Enum.GetValues(typeof(ResourceType)).Length);

            // プレイヤーから資源を削除
            if(p.RemoveResource(randomType, 1))
            {
                Debug.Log($"プレイヤー {p.playerID} は {randomType} を１枚を捨てる");
            }
            else
            {
                i--;   // 資源がなければやり直し
            }
        }

        Debug.Log($"プレイヤー {p.playerID} は計 {amount} 枚の資源を捨てました");
    }

    // タイルの選択処理
    public void TryMOuseDown(HexTile tile)
    {
        if(tile == currentTile)
        {
            Debug.Log("同じタイルは選択できません");
            return;
        }

        MoveRobber(tile);
    }

    // タイルの移動
    private void MoveRobber(HexTile tile)
    {
        currentTile = tile;

        Debug.Log($"盗賊移動: タイルNo.{tile.tileID}, タイル番号： {tile.numberToken}, 資源タイプ： {tile.resourceType}");

        // タイルの更新
        robberInstance.transform.position = currentTile.transform.position + Vector3.up * 0.15f;

        isRobberPhase = false;

        StealResource(tile);

        // イベントターンの終了処理
        if(TurnManager.Instance.currentState == TurnState.Event)
        {
            // イベント処理中なら、イベント処理を終了させる
            EventEnd();
        }

        // 騎士カードによる効果ならば、カードの処理を終了させる
        if(TurnManager.Instance.currentState == TurnState.ResolvingCard)
        {
            // 発展カードの処理中なら、カードの処理を終了させる
            DevCardManager.Instance.OnDevCardUseFinished();
        }
    }

    // 隣接するプレイヤーの取得
    private List<Player> GetAdjacentPlayers(HexTile tile)
    {
        // リストを作成し、頂点に隣接する建物の所有者を取得
        HashSet<Player> player = new HashSet<Player>();

        foreach(var v in tile.vertices)
        {
            if(v.owner != null)
            {
                player.Add(v.owner);
            }
        }

        return new List<Player>(player);
    }

    // 奪取処理
    private void StealResource(HexTile tile)
    {
        var players = GetAdjacentPlayers(tile);

        // 自身は除外
        Player current = TurnManager.Instance.GetCurrentPlayer();
        players.Remove(current);

        if(players.Count == 0)
        {
            Debug.Log("奪える相手が存在しません");
        }
        else if(players.Count <= 1)
        {
            // ランダムで奪取するプレイヤーを選出
            Player target = players[Random.Range(0, players.Count)];

            StealRandomResource(current, target);
        }
    }

    // プレイヤーから資源を奪う処理
    private void StealRandomResource(Player from, Player to)
    {
        List<ResourceType> pool = new List<ResourceType>();

        // 選出されたプレイヤーの資源をリストとして取得
        foreach(var kv in to.resource.resources)
        {
            for(int i = 0; i < kv.Value; i++)
            {
                pool.Add(kv.Key);
            }
        }

        if(pool.Count == 0)
        {
            Debug.Log("相手がいない");
            return;
        }

        // リストからランダムに一枚を選択
        ResourceType stolen = pool[Random.Range(0, pool.Count)];

        // 選ばれた資源を１枚奪取
        to.RemoveResource(stolen, 1);
        from.AddResource(stolen, 1);

        Debug.Log($"プレイヤー {from.playerID} がプレイヤー {to.playerID} から {stolen} を奪った");

        // UIの更新
        ResourcesText.Instance.UiUpdate();
    }

    // 盗賊イベントの終了
    private void EventEnd()
    {
        // ターン状態をActionに変更
        TurnManager.Instance.ChangeState(TurnState.Action);
    }
}
