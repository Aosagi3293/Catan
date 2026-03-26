using UnityEngine;

public class RobberManager : MonoBehaviour
{
    public static RobberManager Instance { get; private set; }

    public bool isRobberPhase = false;
    public HexTile currentTile;

    [Space(20), Header("入力項目")]
    [Header("盗賊オブジェクト")] public GameObject robberObject; // 盗賊のオブジェクト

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

    public void SetupRobber()
    {
        // 盗賊オブジェクトの初期配置設定
        if(currentTile != null && robberObject != null)
        {
            Instantiate(robberObject);
            robberObject.transform.position = currentTile.transform.position + Vector3.up * 0.17f;   // 7番タイルに配置
        }
    }

    // 出目が７なら飛び出し
    public void OnDicedSeven()
    {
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
                Debug.Log($"{p.playerName} は {amount} 枚の資源を捨てる");
            }
            else
            {
                i--;   // 資源がなければやり直し
            }
        }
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

        Debug.Log($"盗賊移動: タイルNo.{tile.tileID} ({tile.resourceType})");

        // タイルの更新
        robberObject.transform.position = currentTile.transform.position + Vector3.up * 0.15f;

        isRobberPhase = false;
    }

    // 資源タイルの生産停止
    // 奪取処理
}
