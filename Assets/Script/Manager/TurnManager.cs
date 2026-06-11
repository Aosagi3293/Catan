using UnityEngine;

public enum TurnState
{
    None,
    TurnStart,
    DiceRoll,
    Action,
    TurnEnd,
    Event,
    ResolvingCard
}

// ターン管理クラス
public class TurnManager : MonoBehaviour
{
    // シングルトンの実装
    public static TurnManager Instance {get; private set;}

    public TurnState currentState;

    public GameState gameState = GameState.Start;

    public bool isSetupPhase => gameState == GameState.Setup;

    public bool isWaitingRoad = false;

    public Vertex lastPlacedSettlement;
    
    bool isDiceRolled = false;

    private int[] setupOrder = new int[]
    {
        0,1,2,3,3,2,1,0
    };

    private int setupIndex = 0;

    public int currentPlayerIndex = 0; // 現在のプレイヤーのインデックス
    private int maxPlayer = 4;  // プレイヤーの最大数

    bool isLogShown = false;    // ログ表示用フラグ

    [Header("デバッグ用")]
    public bool forceDice = false;
    public int forcedDiceValue = 7;
    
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

    private void Start()
    {
        ChangeState(TurnState.None);
    }

    // 初期配置フェーズ開始
    public void StartSetupPhase()
    {
        gameState = GameState.Setup;
        setupIndex = 0;

        currentPlayerIndex = setupOrder[setupIndex];

        isWaitingRoad = false;

        Debug.Log($"初期配置：プレイヤー{currentPlayerIndex + 1}");

        // ターンテキストの更新
        PlayersInfo.Instance.HighlightPlayer();

        GameManager.Instance.UpdateHighlight();
    }

    // 初期配置フェーズで建築が完了したときの処理
    public void OnSetupBuildComplete()
    {
        setupIndex++;

        // 8回終わったかの確認
        if(setupIndex >= setupOrder.Length)
        {
            EndSetupPhase();
            return;
        }

        currentPlayerIndex = setupOrder[setupIndex];

        isWaitingRoad = false;

        Debug.Log($"次の初期配置：プレイヤー{currentPlayerIndex + 1}");

        // ターンテキストの更新
        PlayersInfo.Instance.HighlightPlayer();

        GameManager.Instance.UpdateHighlight();
    }

    // 初期配置フェーズで道の建築が完了したときの処理
    private void EndSetupPhase()
    {
        Debug.Log("初期配置終了");

        gameState = GameState.Play;

        currentPlayerIndex = 0;

        ChangeState(TurnState.TurnStart);
    }

    // ターンの更新処理
    void Update()
    {
        UpdateTurn();   // ターンの更新処理

        if(Input.GetKeyDown(KeyCode.Alpha7))
        {
            forceDice = true;
            forcedDiceValue = 7;
        }

        if(Input.GetKeyDown(KeyCode.Alpha0))
        {
            forceDice = false;
        }
    }

    // ターンの更新処理
    void UpdateTurn()
    {
        if (gameState == GameState.Start) return;
        if (gameState != GameState.Play && gameState != GameState.Setup)
        {
            currentState = TurnState.None;
            return;
        }

        switch(currentState)
        {
            case TurnState.None:
                // 待機
                
                break;
            case TurnState.TurnStart:
                // TurnStartのターン処理
                TurnStart();

                break;
            case TurnState.DiceRoll:
                // DiceRollのターン処理
                DiceRoll();

                break;
            case TurnState.Action:
                // Actionのターン処理
                Action();

                break;
            case TurnState.TurnEnd:
                // TurnEndのターン処理
                TurnEnd();

                break;
            case TurnState.Event:
                // Eventのターン処理
                Event();

                break;
            case TurnState.ResolvingCard:
                // ResolvingCardのターン処理
                ResolvingCard();

                break;
        }
    }

    // ターン開始の処理
    void TurnStart()
    {
        // ターンの開始処理
        Debug.Log($"プレイヤー{currentPlayerIndex + 1}のターン開始");

        // 資源UIをプレイヤーに変化させる
        ResourcesText.Instance.UiUpdate();

        // ターンテキストの更新
        PlayersInfo.Instance.HighlightPlayer();

        // 次のプレイヤーの建築可能な場所のハイライトへ更新
        GameManager.Instance.ResetAllHighlights();

        // 次のプレイヤーの建築可能な場所をハイライト表示
        GameManager.Instance.currentBuildMode = BuildMode.None;
        GameManager.Instance.UpdateHighlight();

        // 次の状態に変更
        ChangeState(TurnState.DiceRoll);
    }

    // ダイスロールの処理
    void DiceRoll()
    {
        if(isDiceRolled) return;
        isDiceRolled = true;

        Debug.Log("ダイスを振る");

        int total = 0; // ダイスの合計値(リセット)

        // デバッグ処理
        if(forceDice)
        {
            total = forcedDiceValue;

            // UI用にそれっぽく分割
            GameManager.Instance.diesAResult = total / 2;
            GameManager.Instance.diesBResult = total - GameManager.Instance.diesAResult;

            Debug.Log($"デバッグダイス：{total}");
        }
        else
        {
            for(int i = 0; i < 2; i++)
            {
                int dice = Random.Range(1, 7);

                GameManager.Instance.DiceResult(i, dice);

                total += dice;
            }
        }

        // UI起動
        DiceUI.Instance.Open();
    }

    // 行動フェーズの処理
    void Action()
    {
        // ビルドパネルをクリック可能にする
        BuildPanelController.Instance.Clickable();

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

    // ターン終了の処理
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

        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 制限カードの解除処理
        current.LiftTheRestriction();

        // 次のプレイヤーのターン開始へ
        ChangeState(TurnState.TurnStart);
    }

    // イベントの処理
    private void Event()
    {
        BuildPanelController.Instance.NotClickable();
    }

    // 発展カードの処理
    private void ResolvingCard()
    {
        BuildPanelController.Instance.NotClickable();
    }

    // 状態の変更メソッド
    public void ChangeState(TurnState newState)
    {
        if(newState == TurnState.DiceRoll) isDiceRolled = false;

        currentState = newState;
    }

    // 現在のプレイヤーを取得するメソッド
    public Player GetCurrentPlayer()
    {
        var pm = PlayerManager.Instance;

        if(pm == null || pm.players == null || pm.players.Count == 0)
            return null;

        if(currentPlayerIndex >= pm.players.Count)
            return null;

        return pm.players[currentPlayerIndex];
    }
}
