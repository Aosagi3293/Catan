using UnityEngine;
using UnityEngine.UIElements;

public class TurnText : MonoBehaviour
{
    // シングルトンの実装
    public static TurnText Instance {get; private set;}

    VisualElement res;
    Label turnText;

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
        UiUpdate();
    }

    private void InitializeUI()
    {
        var uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;

        turnText = root.Q<Label>("TurnText");
    }

    public void UiUpdate()
    {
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
}
