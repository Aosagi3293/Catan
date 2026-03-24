using UnityEngine;
using UnityEngine.UIElements;

public class ResourcesText : MonoBehaviour
{
    // シングルトンの実装
    public static ResourcesText Instance {get; private set;}

    VisualElement res;
    Label Wood;
    Label Brick;
    Label Sheep;
    Label Wheat;
    Label Ore;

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
        InitializeUI();
        SetVisible(false);
    }

    private void InitializeUI()
    {
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        // 背景クリック貫通
        res = root.Q<VisualElement>("VisualElement");
        res.pickingMode = PickingMode.Ignore;
        
        Wood = root.Q<Label>("Wood");
        Brick = root.Q<Label>("Brick");
        Sheep = root.Q<Label>("Sheep");
        Wheat = root.Q<Label>("Wheat");
        Ore = root.Q<Label>("Ore");
    }

    // テキスト表示/非表示
    public void SetVisible(bool visible)
    {
        var display = visible ? DisplayStyle.Flex : DisplayStyle.None;

        res.style.display = display;
    }

    // UI更新
    public void UiUpdate()
    {
        SetVisible(true);

        Player player = TurnManager.Instance.GetCurrentPlayer();

        if(player == null)
        {
            Debug.LogWarning("Player取得失敗");
            return;
        }

        PlayerResourceManager rm = player.GetComponentInChildren<PlayerResourceManager>();

        if(rm == null)
        {
            Debug.LogWarning("ResourceManagerなし");
            return;
        }

        Wood.text = $"木材：{rm.Get(ResourceType.Wood).ToString()}";
        Brick.text = $"レンガ：{rm.Get(ResourceType.Brick).ToString()}";
        Sheep.text = $"羊：{rm.Get(ResourceType.Sheep).ToString()}";
        Wheat.text = $"小麦：{rm.Get(ResourceType.Wheat).ToString()}";
        Ore.text = $"鉱石：{rm.Get(ResourceType.Ore).ToString()}";
    }
}
