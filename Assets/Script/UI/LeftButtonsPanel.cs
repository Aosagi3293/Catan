using UnityEngine;
using UnityEngine.UIElements;

public class LeftButtonsPanel : MonoBehaviour
{
    // シングルトンの実装
    public static LeftButtonsPanel Instance { get; private set; }

    private VisualElement root;
    private Button player;
    private Button chat;
    private Button trade;
    private Button build;

    [SerializeField] private RightPanelManager rightPanelManager;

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

        player = root.Q<Button>("Player");
        chat = root.Q<Button>("Chat");
        trade = root.Q<Button>("Trade");
        build = root.Q<Button>("Build");

        // 背景クリック貫通
        var container = root.Q("LeftButtons");
        container.pickingMode = PickingMode.Ignore;

        player.clicked += () => rightPanelManager.ShowPlayerPanel();
        chat.clicked += () => rightPanelManager.ShowChatPanel();
        trade.clicked += () => rightPanelManager.ShowTradePanel();
        build.clicked += () => rightPanelManager.ShowBuildPanel();

        HideAll();
    }

    // 全ての左のUIを非表示
    public void HideAll()
    {
        player.style.display = DisplayStyle.None;
        chat.style.display = DisplayStyle.None;
        trade.style.display = DisplayStyle.None;
        build.style.display = DisplayStyle.None;
    }

    // 全ての左のUIを表示
    public void ShowAll()
    {
        player.style.display = DisplayStyle.Flex;
        chat.style.display = DisplayStyle.Flex;
        trade.style.display = DisplayStyle.Flex;
        build.style.display = DisplayStyle.Flex;
    }
}
