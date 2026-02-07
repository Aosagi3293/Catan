using UnityEngine;

public class EdgeView : MonoBehaviour
{
    public Edge edgeData;
    public GameObject roadPrefab;

    private void OnMouseDown()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        if(!edgeData.CanBuildRoad(current)) return;

        BuildRoad(current);
    }

    private void BuildRoad(Player p)
    {
        edgeData.hasRoad = true;
        edgeData.owner = p;

        Instantiate(roadPrefab, transform.position, transform.rotation, transform);
    } 
}
