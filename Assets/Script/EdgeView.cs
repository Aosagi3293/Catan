using UnityEngine;

public class EdgeView : MonoBehaviour
{
    public Edge edgeData;

    private void OnMouseDown()
    {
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

        BuildRoad(current);
    }

    private void BuildRoad(Player p)
    {
        edgeData.hasRoad = true;
        edgeData.owner = p;

        GameObject road = Instantiate(PrefabManager.Instance.roadPrefab, transform.position, transform.rotation, transform);
    
        road.GetComponent<Renderer>().material.color = edgeData.owner.playerColor;
    }
}
