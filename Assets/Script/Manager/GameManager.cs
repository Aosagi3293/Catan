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

    public void StartGame()
    {
        TurnManager.Instance.StartSetupPhase();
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
    }

    // ビルドモードを開拓地に設定
    public void SetBuildModeSettlement()
    {
        currentBuildMode = BuildMode.Settlement;
        Debug.Log($"建築モード：{currentBuildMode}");
    }

    // ビルドモードを都市に設定
    public void SetBuildModeCity()
    {
        currentBuildMode = BuildMode.City;
        Debug.Log($"建築モード：{currentBuildMode}");
    }

    // 頂点がクリックされた際,現在のビルドモードに応じて、頂点に建物を建てるか、都市にアップグレードするかを判断する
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
}
