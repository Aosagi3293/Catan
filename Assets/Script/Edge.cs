using UnityEngine;

[System.Serializable]
public class Edge
{
    public Vertex a;
    public Vertex b;
    
    public bool hasRoad = false;
    public Player owner = null;

    public Vector3 Center => (a.transform.position + b.transform.position) / 2f;

    // 道路の建設条件チェック
    public bool CanBuildRoad(Player p)
    {
        // 既に道路があるなら使用禁止
        if(hasRoad) return false;

        // 頂点a又は頂点bに他のプレイヤーの建築があれば建設禁止
        if(a.owner != p && a.owner != null || 
            b.owner != p && b.owner != null) return false;

        // 頂点a又は頂点bに自身の建物があるのなら建設可能
        if(a.owner == p || b.owner == p) return true;

        // 頂点aに同じ所有者の道路があるなら建設可能
        foreach(var edge in a.adjacentEdges)
            if(edge.owner == p) return true;

        // 頂点bに同じ所有者の道路があるなら建設可能
        foreach(var edge in b.adjacentEdges)
            if(edge.owner == p) return true;

        return false;
    }
}