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

    // ここは仮置き
    private void Start()
    {
        currentBuildMode = BuildMode.Settlement;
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

    public void OnVertexClicked(Vertex vertex)
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        if(currentBuildMode == BuildMode.Settlement)
        {
            if(vertex.CanBuild(current))
            {
                vertex.BuildSettlement();
            }
        }

        if(currentBuildMode == BuildMode.City)
        {
            if(vertex.CanUpgrade(current))
            {
                vertex.UpgradeToCity();
            }
        }
    }

    public void OnEdgeClicked(Edge edge, Transform edgeTransform)
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        if(currentBuildMode == BuildMode.Road)
        {
            if(edge.CanBuildRoad(current))
            {
                EdgeBuilder.Build(edge, current, edgeTransform);
            }
        }
    }
}
