using UnityEngine;

public class EdgeView : MonoBehaviour
{
    public Edge edgeData;

    private void OnMouseDown()
    {
        if(TurnManager.Instance.gameState == GameState.Result) return;

        Player current = TurnManager.Instance.GetCurrentPlayer();

        if(TurnManager.Instance.isSetupPhase)
        {
            if(!SetupRoadPlacer.CanPlaceRoad(edgeData)) return;

            EdgeBuilder.Build(edgeData, current, transform);

            SetupRoadPlacer.CompleteRoad();

            return;
        }

        // 通常ゲームはGameManagerに任せる
        GameManager.Instance.OnEdgeClicked(edgeData, transform);
    }
}
