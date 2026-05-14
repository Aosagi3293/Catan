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

    // デッキをシャッフルする
    public void Shuffle()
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
