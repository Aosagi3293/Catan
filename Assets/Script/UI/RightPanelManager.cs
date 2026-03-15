using UnityEngine;
using UnityEngine.UIElements;

public class RightPanelManager : MonoBehaviour
{
    private VisualElement root;

    private VisualElement playerPanel;
    private VisualElement chatPanel;
    private VisualElement tradePanel;
    private VisualElement buildPanel;

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        playerPanel = root.Q("Player");
        chatPanel = root.Q("Chat");
        tradePanel = root.Q("Trade");
        buildPanel = root.Q("Build");

        var container = root.Q("ContentContainer");
        container.pickingMode = PickingMode.Ignore;

        ShowPlayerPanel();
    }

    private void HideAll()
    {
        playerPanel.style.display = DisplayStyle.None;
        chatPanel.style.display = DisplayStyle.None;
        tradePanel.style.display = DisplayStyle.None;
        buildPanel.style.display = DisplayStyle.None;
    }

    public void ShowPlayerPanel()
    {
        HideAll();
        playerPanel.style.display = DisplayStyle.Flex;
    }

    public void ShowChatPanel()
    {
        HideAll();
        chatPanel.style.display = DisplayStyle.Flex;
    }

    public void ShowTradePanel()
    {
        HideAll();
        tradePanel.style.display = DisplayStyle.Flex;
    }

    public void ShowBuildPanel()
    {
        HideAll();
        buildPanel.style.display = DisplayStyle.Flex;
    }
}
