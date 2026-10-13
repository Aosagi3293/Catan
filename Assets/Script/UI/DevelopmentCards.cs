using UnityEngine;
using UnityEngine.UIElements;

// 開発カードのUI管理クラス
public class CardData
{
    public static float width = 180;  // カードの幅
    public static float height = 300; // カードの高さ
}

public class DevelopmentCards : MonoBehaviour
{
    // シングルトンの実装
    public static DevelopmentCards Instance {get; private set;}

    VisualElement res;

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
        var root = uiDocument.rootVisualElement;

        res = root.Q<VisualElement>("DevelopmentCards");
    }

    // カードの作成
    public void CreateCard(DevCardData cardType)
    {
        // カードの作成
        var card = new Button();
        card.style.width = CardData.width;
        card.style.height = CardData.height;

        // 親の設定
        res.Add(card);

        // カードの情報設定
        if(cardType.icon != null)
        {
            card.style.backgroundImage = new StyleBackground(cardType.icon.texture);
        }

        DevCardType targetType = cardType.type;
        int targetID = cardType.cardID;

        // クリックイベント設定
        card.clicked += () =>
        {
            // カードの使用処理
            DevCardManager.Instance.UseDevCard(targetType);

            // 発展カードのUIの更新
            Player current = TurnManager.Instance.GetCurrentPlayer();
            current.RemoveDevCard(targetType, targetID);
        };
    }

    // カードの削除
    public void RemoveCard()
    {
        res.Clear();
    }
}
