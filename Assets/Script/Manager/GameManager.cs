using UnityEngine;

public enum GameState
{
    None,
    Start,
    Setup,
    Play,
    Result
}

public enum BuildMode
{
    None,
    Road,
    Settlement,
    City
}

public class GameManager : MonoBehaviour
{
    // シングルトンの実装
    public static GameManager Instance {get; private set;}

    public int diesAResult;
    public int diesBResult;

    public BuildMode currentBuildMode = BuildMode.None;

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

    // ゲーム開始処理
    public void StartGame()
    {
        // 初期配置フェーズ開始
        TurnManager.Instance.StartSetupPhase();

        // 左のUIを表示
        LeftButtonsPanel.Instance.ShowAll();

        // 右のUIをプレイヤーパネルに切り替えて表示
        RightPanelManager.Instance.ShowPlayerPanel();

        ResetGame();
    }

    // ゲームのリセット処理
    public void ResetGame()
    {
        DevCardDeck.Instance.Reset();
    }

    // ダイスの結果を記録
    public void DiceResult(int i, int dies)
    {
        if(i == 0) diesAResult = dies;
        else diesBResult = dies;
    }

    // ビルドモードを街道に設定
    public void SetBuildModeRoad()
    {
        currentBuildMode = BuildMode.Road;
        Debug.Log($"建築モード：{currentBuildMode}");

        // 道の建築可能な辺をハイライト表示
        UpdateHighlight();
    }

    // ビルドモードを開拓地に設定
    public void SetBuildModeSettlement()
    {
        currentBuildMode = BuildMode.Settlement;
        Debug.Log($"建築モード：{currentBuildMode}");

        // 開拓地の建築可能な頂点をハイライト表示
        UpdateHighlight();
    }

    // ビルドモードを都市に設定
    public void SetBuildModeCity()
    {
        currentBuildMode = BuildMode.City;
        Debug.Log($"建築モード：{currentBuildMode}");

        // 都市の建築可能な頂点をハイライト表示
        UpdateHighlight();
    }

    // 頂点がクリックされた際、現在のビルドモードに応じて、頂点に建物を建てるか、都市にアップグレードするかを判断する
    public void OnVertexClicked(Vertex vertex)
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 現在のビルドモードがSettlementの場合、頂点に開拓地を建てる
        if(currentBuildMode == BuildMode.Settlement)
        {
            if(vertex.CanBuild(current))
            {
                vertex.BuildSettlement();
            }
        }

        // 現在のビルドモードがCityの場合、頂点に建てられた建物を都市にアップグレードする
        if(currentBuildMode == BuildMode.City)
        {
            if(vertex.CanUpgrade(current))
            {
                vertex.UpgradeToCity();
            }
        }
    }

    // 辺がクリックされた際、現在のビルドモードに応じて、辺に道路を建てるかを判断する
    public void OnEdgeClicked(Edge edge, Transform edgeTransform)
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 現在のビルドモードがRoadの場合、辺に道路を建てる
        if(currentBuildMode == BuildMode.Road)
        {
            if(edge.CanBuildRoad(current))
            {
                EdgeBuilder.Build(edge, current, edgeTransform);
            }
        }
    }

    // 全ての頂点と辺のハイライトをリセット
    public void ResetAllHighlights()
    {
        foreach(var v in BoardBuilder.Instance.vertices)
        {
            // 頂点リセット
            v.ResetHighlight();
        }

        foreach(var e in BoardBuilder.Instance.edges)
        {
            // 辺リセット
            e.view.ResetHighlight();
        }
    }

    // 建築可能な場所をハイライト表示
    public void UpdateHighlight()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 完全リセット（色・点滅など）
        ResetAllHighlights();

        // 初期配置フェーズ
        if(TurnManager.Instance.isSetupPhase)
        {
            if(TurnManager.Instance.isWaitingRoad)
            {
                // 頂点は非表示
                foreach(var v in BoardBuilder.Instance.vertices)
                    v.Hide();

                // 道のみ表示
                foreach(var edge in BoardBuilder.Instance.edges)
                {
                    bool canBuild = edge.CanBuildRoad(current);
                    edge.view.EdgeHighlight(canBuild);
                }
            }
            else
            {
                // 辺は非表示
                foreach(var e in BoardBuilder.Instance.edges)
                    e.view.Hide();

                // 家のみ表示
                foreach(var vertex in BoardBuilder.Instance.vertices)
                {
                    bool canBuild = vertex.CanBuild(current);
                    vertex.VertexHighlight(canBuild);
                }
            }

            return;
        }

        // 通常フェーズ
        switch(currentBuildMode)
        {
            case BuildMode.Settlement:

                // 辺は非表示
                foreach(var e in BoardBuilder.Instance.edges)
                    e.view.Hide();

                foreach(var vertex in BoardBuilder.Instance.vertices)
                {
                    bool canBuild = vertex.CanBuild(current);
                    vertex.VertexHighlight(canBuild);
                }
                break;

            case BuildMode.Road:

                // 頂点は非表示
                foreach(var v in BoardBuilder.Instance.vertices)
                    v.Hide();

                foreach(var edge in BoardBuilder.Instance.edges)
                {
                    bool canBuild = edge.CanBuildRoad(current);
                    edge.view.EdgeHighlight(canBuild);
                }
                break;

            case BuildMode.City:

                // 辺は非表示
                foreach(var e in BoardBuilder.Instance.edges)
                    e.view.Hide();
                    foreach(var vertex in BoardBuilder.Instance.vertices)
                {
                    bool canBuild = vertex.CanUpgrade(current);
                    vertex.VertexHighlight(canBuild);
                }
                break;

            case BuildMode.None:

                // 全非表示（ターン開始時など）
                HideAll();
                break;
        }
    }

    // 全ての頂点と辺を非表示
    public void HideAll()
    {
        foreach(var v in BoardBuilder.Instance.vertices)
            v.Hide();

        foreach(var e in BoardBuilder.Instance.edges)
            e.view.Hide();
    }

    // 発展カードのコスト確認
    public void CanCardDraw()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 発展カードの所持数制限
        if(current.devCards.Count >= 10)
        {
            Debug.Log("発展カードの所持数が上限に達しています");
            return;
        }

        // コストが払えるか確認
        if(BuildCostManager.Instance.CanBuildCost(current, BuildType.Development))
        {
            // カードを引く
            var card = DevCardDeck.Instance.DrawCard();
            if(card != null)
            {
                // カードをプレイヤーに追加
                current.devCards.Add(card);
                current.usedThisTurn.Add(card);
                DevelopmentCards.Instance.CreateCard(card);
            }
        }
        else
        {
            Debug.Log("資源が足りません");
        }
    }
}
