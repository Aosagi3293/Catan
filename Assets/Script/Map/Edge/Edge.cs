using UnityEngine;

[System.Serializable]
public class Edge
{
    public Vertex a;
    public Vertex b;
    
    public bool hasRoad = false;
    public Player owner = null;

    public Vector3 Center => (a.transform.position + b.transform.position) / 2f;

    public EdgeView view; // EdgeViewへの参照

    // 道の建設条件チェック
    public bool CanBuildRoad(Player p)
    {
        // 初期配置中は最後に置かれた開拓地の隣接辺にのみ建築が可能
        if(TurnManager.Instance.isSetupPhase)
        {
            var last = TurnManager.Instance.lastPlacedSettlement;

            if(last == null) return false;

            if(last != a && last != b) return false;
        }

        // 初期配置以外でコストが足りなければ建築不可
        if(!TurnManager.Instance.isSetupPhase)
        {
            if(!BuildCostManager.Instance.CanBuildCost(p, BuildType.Road)) return false;
        }

        // 既に道があるなら建築不可
        if(hasRoad) return false;

        // 頂点a又は頂点bに他のプレイヤーの建築があれば建不可
        if(a.owner != null && a.owner != p || 
            b.owner != null && b.owner != p) return false;

        // 頂点a又は頂点bに自身の建物があるのなら建設可能
        if(a.owner == p || b.owner == p) return true;

        // 隣接している頂点に自身の建物があるかを調べる
        if(IsConnectedToOwnRoad(p)) return true;

        return false;
    }

    private bool IsConnectedToOwnRoad(Player p)
    {
        // 頂点aに同じ所有者の道があるなら建設可能
        foreach(var edge in a.adjacentEdges)
            if(edge.owner == p) return true;

        // 頂点bに同じ所有者の道があるなら建設可能
        foreach(var edge in b.adjacentEdges)
            if(edge.owner == p) return true;

        return false;
    }
}