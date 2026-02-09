using UnityEngine;

public class EdgeView : MonoBehaviour
{
    public Edge edgeData;

    private void OnMouseDown()
    {
        Debug.Log("クリックされた");

        Player current = TurnManager.Instance.GetCurrentPlayer();

        if(!edgeData.CanBuildRoad(current)) return;

        BuildRoad(current);
    }

    private void BuildRoad(Player p)
    {
        Debug.Log("道路を建てる");

        edgeData.hasRoad = true;
        edgeData.owner = p;

        GameObject road = Instantiate(PrefabManager.Instance.vertexPrefab, transform.position, transform.rotation, transform);
    
        road.GetComponent<Renderer>().material.color = edgeData.owner.playerColor;
    }
}
