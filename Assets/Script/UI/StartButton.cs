using UnityEngine;
using UnityEngine.UIElements;

public class StartUI : MonoBehaviour
{
    public static StartUI Instance { get; private set; }

    private VisualElement root;
    private Button startButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        InitializeUI();
        Show();
    }

    // UIの初期化
    private void InitializeUI()
    {
        var uiDoc = GetComponent<UIDocument>();
        root = uiDoc.rootVisualElement;

        startButton = root.Q<Button>("StartButton");
        startButton.clicked += OnStartClicked;
    }

    // スタートボタンがクリックされたときの処理
    void OnStartClicked()
    {
        SoundManager.Instance.PlayClickAudio();

        Hide();

        // ゲーム開始
        GameManager.Instance.StartGame();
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