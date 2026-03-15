using UnityEngine;
using UnityEngine.UIElements;

public class LeftButtonsPanel : MonoBehaviour
{
    private VisualElement root;
    private Button player;
    private Button chat;
    private Button trade;
    private Button build;

    [SerializeField] private RightPanelManager rightPanelManager;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        player = root.Q<Button>("Player");
        chat = root.Q<Button>("Chat");
        trade = root.Q<Button>("Trade");
        build = root.Q<Button>("Build");

        var container = root.Q("LeftButtons");
        container.pickingMode = PickingMode.Ignore;

        player.clicked += () => rightPanelManager.ShowPlayerPanel();
        chat.clicked += () => rightPanelManager.ShowChatPanel();
        trade.clicked += () => rightPanelManager.ShowTradePanel();
        build.clicked += () => rightPanelManager.ShowBuildPanel();
    }
}
