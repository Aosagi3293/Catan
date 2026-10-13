using UnityEngine;
using System.Collections.Generic;

public class DevCardDeck : MonoBehaviour
{
    // シングルトンの実装
    public static DevCardDeck Instance {get; private set;}

    public List<DevCardData> deck = new List<DevCardData>();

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

    public void Reset()
    {
        deck.Clear();

        InitializeDeck();

        Shuffle();
    }

    // デッキにすべての開発カード（計25枚）をセットする
    private void InitializeDeck()
    {
        // 1. 騎士カード (14枚)
        AddCardsToDeck("DevCards/Knight", 14);

        // 2. 勝利点カード (5枚)
        AddCardsToDeck("DevCards/VictoryPoint", 5);

        // 3. 街道構築 (2枚)
        AddCardsToDeck("DevCards/RoadBuilding", 2);

        // 4. 発展 (2枚)
        AddCardsToDeck("DevCards/YearOfPlenty", 2);

        // 5. 独占 (2枚)
        AddCardsToDeck("DevCards/Monopoly", 2);
    }

    // 指定されたパスのカードを指定枚数追加する補助メソッド
    private void AddCardsToDeck(string path, int count)
    {
        DevCardData originalCardData = Resources.Load<DevCardData>(path);
        if (originalCardData != null)
        {
            for (int i = 0; i < count; i++)
            {
                // 元データを複製（Instantiate）して、それぞれ独立したインスタンスにする
                DevCardData newCard = Instantiate(originalCardData);
                
                // デッキに追加
                deck.Add(newCard);
                
                // 現在のデッキの総数（deck.Count - 1）を通し番号のユニークなIDとして設定
                newCard.cardID = deck.Count - 1; 
            }
        }
        else
        {
            Debug.LogWarning($"カードデータが見つかりません: Resources/{path}");
        }
    }

    // デッキをシャッフルする
    private void Shuffle()
    {
        for(int i = 0; i < deck.Count; i++)
        {
            var temp = deck[i];
            int rand = Random.Range(i, deck.Count);
            deck[i] = deck[rand];
            deck[rand] = temp;
        }
    }

    // デッキからカードを引く
    public DevCardData DrawCard()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        BuildCostManager.Instance.PayCost(current, BuildType.Development);

        // デッキが空でないことを確認
        if(deck.Count == 0)
        {
            Debug.LogWarning("カードがありません");
            return null;
        }

        var card = deck[0];
        deck.RemoveAt(0);
        return card;
    }
}
