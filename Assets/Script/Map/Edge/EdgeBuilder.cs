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

        // 街道建設カードの効果で建てた道の場合はコストを支払わない
        if(DevCardManager.Instance.canRoadBuildingCardPlay)
        {
            // 建てた道のカウント
            DevCardManager.Instance.BuiltRoads++;

            if(DevCardManager.Instance.BuiltRoads >= 2)
            {
                // 街道建設カードの処理終了
                DevCardManager.Instance.OnDevCardUseFinished();

                DevCardManager.Instance.canRoadBuildingCardPlay = false;
            }
        }
        else
        {
            // コストの支払い
            BuildCostManager.Instance.PayCost(p, BuildType.Road);
        }
        
        if(TurnManager.Instance.isSetupPhase)
        {
            TurnManager.Instance.isWaitingRoad = false;
            TurnManager.Instance.lastPlacedSettlement = null;
            TurnManager.Instance.OnSetupBuildComplete();
        }
        
        GameManager.Instance.UpdateHighlight();
    }
}