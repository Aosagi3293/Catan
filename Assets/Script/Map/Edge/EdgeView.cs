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

            BuildRoad(current);

            SetupRoadPlacer.CompleteRoad();

            return;
        }

        // 通常時
        if(!edgeData.CanBuildRoad(current)) return;

        if (BuildCostManager.Instance.PayCost(current, BuildType.Road))
        {
            BuildRoad(current);
            Debug.Log("道を建設");
        }
        else
        {
            Debug.Log("資源不足で建設不可");
        }
    }

    // 道の作成
    private void BuildRoad(Player p)
    {
        edgeData.hasRoad = true;
        edgeData.owner = p;

        GameObject road = Instantiate(PrefabManager.Instance.roadPrefab, transform.position, transform.rotation, transform);
    
        road.GetComponent<Renderer>().material.color = edgeData.owner.playerColor;
    }
}
