using UnityEngine;
using UnityEngine.UIElements;

public class BuildPanelController : MonoBehaviour
{
    // シングルトンの実装
    public static BuildPanelController Instance {get; private set;}

    private VisualElement root;
    private Button roadButton;
    private Button settlementButton;
    private Button cityButton;
    private Button developmentButton;

    private void Awake()
    {
        // If文でInstanceがnullでない、かつInstanceが自分自身でない場合はインスタンスを破壊する
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // そうでなければInstanceに自分自身を代入する
        Instance = this;
    }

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

    public void NotClickable()
    {
        roadButton.SetEnabled(false);
        settlementButton.SetEnabled(false);
        cityButton.SetEnabled(false);
        developmentButton.SetEnabled(false);
    }

    public void Clickable()
    {
        roadButton.SetEnabled(true);
        settlementButton.SetEnabled(true);
        cityButton.SetEnabled(true);
        developmentButton.SetEnabled(true);
    }
}
