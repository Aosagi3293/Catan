using UnityEngine;
using UnityEngine.UIElements;

public class TurnText : MonoBehaviour
{
    // シングルトンの実装
    public static TurnText Instance {get; private set;}

    Label turnText;

    private VisualElement root;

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
    }

    private void InitializeUI()
    {
        var uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        Hide();

        turnText = root.Q<Label>("TurnText");
    }

    public void UiUpdate()
    {
        Show();

        Player player = TurnManager.Instance.GetCurrentPlayer();

        if(player == null)
        {
            Debug.LogWarning("Player取得失敗");
            return;
        }

        if(turnText == null)
        {
            Debug.LogWarning("turnText取得失敗");
            return;
        }

        turnText.text = $"ターン：Player{player.playerID + 1}";
    }

    // 表示
    public void Show()
    {
        root.style.display = DisplayStyle.Flex;
    }

    // 非表示
    public void Hide()
    {
        root.style.display = DisplayStyle.None;
    }
}
