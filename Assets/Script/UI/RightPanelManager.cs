using UnityEngine;
using UnityEngine.UIElements;

public class RightPanelManager : MonoBehaviour
{
    // シングルトンの実装
    public static RightPanelManager Instance { get; private set; }

    private VisualElement root;

    private VisualElement playerPanel;
    private VisualElement chatPanel;
    private VisualElement tradePanel;
    private VisualElement buildPanel;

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

        playerPanel = root.Q("Player");
        chatPanel = root.Q("Chat");
        tradePanel = root.Q("Trade");
        buildPanel = root.Q("Build");

        // 背景クリック貫通
        var container = root.Q("ContentContainer");
        container.pickingMode = PickingMode.Ignore;

        HideAll();
    }

    // 全ての右のUIを非表示
    public void HideAll()
    {
        playerPanel.style.display = DisplayStyle.None;
        chatPanel.style.display = DisplayStyle.None;
        tradePanel.style.display = DisplayStyle.None;
        buildPanel.style.display = DisplayStyle.None;
    }

    // プレイヤーパネルを表示
    public void ShowPlayerPanel()
    {
        HideAll();
        playerPanel.style.display = DisplayStyle.Flex;
    }

    // チャットパネルを表示
    public void ShowChatPanel()
    {
        HideAll();
        chatPanel.style.display = DisplayStyle.Flex;
    }

    // トレードパネルを表示
    public void ShowTradePanel()
    {
        HideAll();
        tradePanel.style.display = DisplayStyle.Flex;
    }

    // ビルドパネルを表示
    public void ShowBuildPanel()
    {
        HideAll();
        buildPanel.style.display = DisplayStyle.Flex;
    }
}
