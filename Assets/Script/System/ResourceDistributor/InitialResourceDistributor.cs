using UnityEngine;

public static class InitialResourceDistributor
{
    public static void Distribute(Vertex v, Player p)
    {
        Debug.Log($"初期資源配布：{p.name}");

        foreach(var tile in v.adjacentTiles)
        {
            if(tile.resourceType == ResourceType.None) continue;

            p.AddResource(tile.resourceType, 1);

            Debug.Log($"{tile.resourceType} +1");
        }
    }
}