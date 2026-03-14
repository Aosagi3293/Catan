using UnityEngine;
using UnityEngine.UIElements;

public class BuildPanelController : MonoBehaviour
{
    private VisualElement root;
    private Button roadButton;
    private Button settlementButton;
    private Button cityButton;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        roadButton = root.Q<Button>("RoadButton");
        settlementButton = root.Q<Button>("SettlementButton");
        cityButton = root.Q<Button>("CityButton");

        roadButton.clicked += () => GameManager.Instance.SetBuildModeRoad();
        settlementButton.clicked += () => GameManager.Instance.SetBuildModeSettlement();
        cityButton.clicked += () => GameManager.Instance.SetBuildModeCity();
    }
}
