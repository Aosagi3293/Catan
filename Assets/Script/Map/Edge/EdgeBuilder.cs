using UnityEngine;

public static class EdgeBuilder
{
    public static void Build(Edge edge, Player p, Transform edgeTransform)
    {
        edge.hasRoad = true;
        edge.owner = p;

        GameObject road = Object.Instantiate(
            PrefabManager.Instance.roadPrefab,
            edgeTransform.position,
            edgeTransform.rotation,
            edgeTransform
        );

        road.GetComponent<Renderer>().material = p.playerColor;

        // コストの支払い
        BuildCostManager.Instance.PayCost(p, BuildType.Road);

        if(TurnManager.Instance.isSetupPhase)
        {
            TurnManager.Instance.isWaitingRoad = false;
            TurnManager.Instance.lastPlacedSettlement = null;
            TurnManager.Instance.OnSetupBuildComplete();
        }
        
        GameManager.Instance.UpdateHighlight();
    }
}