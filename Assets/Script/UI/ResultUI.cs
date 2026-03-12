using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using System.Collections;

public class ResultUI : MonoBehaviour
{
    // シングルトンの実装
    public static ResultUI Instance {get; private set;}

    VisualElement root;
    Label winnerText;
    Button homeButton;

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
        Hide();
    }

    private void InitializeUI()
    {
        var uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        winnerText = root.Q<Label>("WinnerText");

        homeButton = root.Q<Button>("HomeButton");
        homeButton.clicked += OnHomeClicked;
    }

    private void OnHomeClicked()
    {
        SoundManager.Instance.PlayClickAudio();

        StartUI.Instance.Show();
        Hide();

        // 仮置きシーンリセット
        StartCoroutine(ResetScene());
    }

    private IEnumerator ResetScene()
    {
        yield return new WaitForSeconds(0.3f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 表示
    public void Show(Player player)
    {
        root.style.display = DisplayStyle.Flex;

        // 勝者テキスト
        winnerText.text = $"勝者：{player.playerID + 1}";
    }

    // 非表示
    public void Hide()
    {
        root.style.display = DisplayStyle.None;
    }
}
