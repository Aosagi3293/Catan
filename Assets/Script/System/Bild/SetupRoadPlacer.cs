using UnityEngine;

public static class SetupRoadPlacer
{
    public static Vertex pendingVertex;

    public static bool isWaitingRoad => pendingVertex != null;

    public static void StartRoadPlacement(Vertex v)
    {
        pendingVertex = v;

        Debug.Log("隣接Edgeに街道を置いてください");
    }

    public static bool CanPlaceRoad(Edge e)
    {
        return e.a == pendingVertex || 
                e.b == pendingVertex;
    }

    public static void CompleteRoad()
    {
        pendingVertex = null;

        TurnManager.Instance.OnSetupBuildComplete();
    }
}
