using UnityEngine;

public enum DevCardType
{
    None,
    Knight,
    VictoryPoint,
    RoadBuilding,
    YearOfPlenty,
    Monopoly
}

[CreateAssetMenu(menuName = "Catan/DevCard")]
public class DevCardData : ScriptableObject
{
    public string name;
    public DevCardType type;
    public Sprite icon;
    public int cardID;
}
