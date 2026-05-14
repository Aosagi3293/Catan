using UnityEngine;
using UnityEngine.UIElements;

public class BuildPanelController : MonoBehaviour
{
    private VisualElement root;
    private Button roadButton;
    private Button settlementButton;
    private Button cityButton;
    private Button developmentButton;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        roadButton = root.Q<Button>("RoadButton");
        settlementButton = root.Q<Button>("SettlementButton");
        cityButton = root.Q<Button>("CityButton");
        developmentButton = root.Q<Button>("DevelopmentButton");

        roadButton.clicked += () => GameManager.Instance.SetBuildModeRoad();
        settlementButton.clicked += () => GameManager.Instance.SetBuildModeSettlement();
        cityButton.clicked += () => GameManager.Instance.SetBuildModeCity();
        developmentButton.clicked += () => GameManager.Instance.CanCardDraw();
    }
}
