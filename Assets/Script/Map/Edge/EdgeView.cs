using UnityEngine;

public class EdgeView : MonoBehaviour
{
    public Edge edgeData;

    Renderer renderer;

    private void Start()
    {
        // EdgeViewをEdgeデータに紐づける
        edgeData.view = this;

        renderer = GetComponent<Renderer>();
    }

    private void OnMouseDown()
    {
        if(TurnManager.Instance.gameState == GameState.Result) return;

        Player current = TurnManager.Instance.GetCurrentPlayer();

        if(TurnManager.Instance.isSetupPhase)
        {
            if(!edgeData.CanBuildRoad(current)) return;

            EdgeBuilder.Build(edgeData, current, transform);

            return;
        }

        // 通常ゲームはGameManagerに任せる
        GameManager.Instance.OnEdgeClicked(edgeData, transform);
    }

    public void Show()
    {
        Color color = renderer.material.color;
        color.a = 1f;
        renderer.material.color = color;
    }

    public void Hide()
    {
        Color color = renderer.material.color;
        color.a = 0f;
        renderer.material.color = color;
    }

    public void ResetHighlight()
    {
        Color color = renderer.material.color;
        color.a = 1f;
        renderer.material.color = color;
    }

    // ハイライト表示
    public void EdgeHighlight(bool canBuild)
    {
        // 現在の色を取得
        Color color = renderer.material.color;

        // 建築可能なら完全に表示、そうでなければ半透明
        color.a = canBuild ? 1f : 0.2f;
        renderer.material.color = color;
    }
}
