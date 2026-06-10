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
    public string cardName;
    public DevCardType cardType;
    public Sprite icon;
}
