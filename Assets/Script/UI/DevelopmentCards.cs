using UnityEngine;
using UnityEngine.UIElements;

// 開発カードのUI管理クラス
public class CardData
{
    public static float width = 100;  // カードの幅
    public static float height = 200; // カードの高さ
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

        res = root.Q<VisualElement>("ResourcesElement");
    }

    // カードの作成
    public void CreateCard(DevCardDeck cardType)
    {
        // カードの作成
        var card = new Button();
        card.style.width = CardData.width;
        card.style.height = CardData.height;

        // 親の設定
        res.Add(card);
    }
}
