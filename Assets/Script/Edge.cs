using UnityEngine;

[System.Serializable]
public class Edge
{
    public Vertex a;
    public Vertex b;
    
    public bool hasRoad = false;
    public Player owner = null;

    public Vector3 Center => (a.transform.position + b.transform.position) / 2f;

    // 道路の建築判定
    public bool CanBuildRoad(Player p)
    {
        if(hasRoad) return false;

        if(a.owner == p || b.owner == p) return true;

        return false;
    }
}