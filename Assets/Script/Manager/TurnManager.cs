using UnityEngine;

public enum TurnState
{
    TurnStart,
    DiceRoll,
    Acton,
    TurnEnd
}

// ターン管理クラス
public class TurnManager : MonoBehaviour
{
    // シングルトンの実装
    public static TurnManager Instance {get; private set;}

    private TurnState currentState;

    public bool isSetupPhase = true;    // 初期配置を確認するフラグ

    public int currentPlayerIndex = 0; // 現在のプレイヤーのインデックス
    private int maxPlayer = 4;  // プレイヤーの最大数
    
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

    void Start()
    {
        // リセット用
        ChangeState(TurnState.TurnStart);
    }

    void Update()
    {
        UpdateTurn();   // ターンの更新処理
    }

    void UpdateTurn()
    {
        switch(currentState)
        {
            case TurnState.TurnStart:
                // TurnStartのターン処理
                TurnStart();

                break;
            case TurnState.DiceRoll:
                // DiceRollのターン処理
                DiceRoll();

                break;
            case TurnState.Acton:
                // Actonのターン処理
                Acton();

                break;
            case TurnState.TurnEnd:
                // TurnEndのターン処理
                TurnEnd();

                break;
        }
    }

    void TurnStart()
    {
        // ターンの開始処理
        Debug.Log($"プレイヤー{currentPlayerIndex + 1}のターン開始");

        // 次の状態に変更
        ChangeState(TurnState.DiceRoll);
    }

    void DiceRoll()
    {
        // ダイスロールの処理
        Debug.Log($"ダイスを振る");

        int diceResult = 0; // ダイスの合計値(リセット)

        for(int i = 0; i < 2; i++)
        {
            int dice = Random.Range(1, 7);
    //        Debug.Log($"ダイス{i + 1}の結果： {dice}");

            diceResult += dice;
        }
    //    Debug.Log($"プレイヤー{currentPlayerIndex + 1}のダイスの結果： {diceResult}");

        // 次の状態に変更
        ChangeState(TurnState.Acton);
    }

    bool isLogShown = false;    // ログ表示用フラグ
    void Acton()
    {
        // 行動フェーズの処理
        if(!isLogShown) Debug.Log($"行動フェーズ"); // 一度だけ表示
        isLogShown = true;  // ログ表示用フラグを立てる

        // 次の状態に変更
        if(Input.GetKeyDown(KeyCode.Space))
        {
            // テスト用：スペースキーでターン終了
            ChangeState(TurnState.TurnEnd);
        }
    }

    void TurnEnd()
    {
        // ターンの終了処理
        Debug.Log($"ターン終了");
        isLogShown = false; // ログ表示用フラグリセット

        currentPlayerIndex++;

        if(currentPlayerIndex >= maxPlayer)
        {
            currentPlayerIndex = 0;
        }

        // 次のプレイヤーのターン開始へ
        ChangeState(TurnState.TurnStart);
    }

    // 状態の変更メソッド
    void ChangeState(TurnState newState)
    {
        currentState = newState;
    }

    // 現在のプレイヤーを取得するメソッド
    public Player GetCurrentPlayer()
    {
        return PlayerManager.Instance.players[currentPlayerIndex];
    }
}
