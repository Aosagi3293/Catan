using UnityEngine;

public class DevCardManager : MonoBehaviour
{
    // シングルトンの実装
    public static DevCardManager Instance {get; private set;}

    private DevCardType cardType;

    private Player LargestArmyPlayer;   // 最大騎士力を持つプレイヤーを識別

    public bool canRoadBuildingCardPlay = false;

    public int BuiltRoads = 0;  // 街道建設カードで建てた道路の数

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

    public void UseDevCard(DevCardType cardType)
    {
        TurnManager.Instance.ChangeState(TurnState.ResolvingCard);

        switch(cardType)
        {   
            case DevCardType.None:

                break;
            case DevCardType.Knight:

                // 騎士カードの効果実装
                KnightCardPlay();

                break;
            case DevCardType.VictoryPoint:

                // 勝利ポイントカードの効果実装
                VictoryPointCardPlay();

                break;
            case DevCardType.RoadBuilding:

                // 街道建設カードの効果実装
                RoadBuildingCardPlay();

                break;
            case DevCardType.YearOfPlenty:

                // 発見カードの効果実装
                YearOfPlentyCardPlay();

                break;
            case DevCardType.Monopoly:

                // 独占カードの効果実装
                MonopolyCardPlay();

                break;
        }
    }

    // 騎士カードの効果実装
    private void KnightCardPlay()
    {
        // 盗賊の移動を可能にする
        RobberManager.Instance.isRobberPhase = true;

        // プレイヤーの騎士カードの使用枚数を加算
        Player current = TurnManager.Instance.GetCurrentPlayer();
        current.knightPoints++;

        CheckLargestArmy();
    }

    // 最大騎士力のチェック
    private void CheckLargestArmy()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        // もし騎士力ポイントが3以上かつプレイヤーの中で最大なら最大騎士力を付与
        if(current.knightPoints >= 3 && 
        (LargestArmyPlayer == null || 
        current.knightPoints > LargestArmyPlayer.knightPoints))
        {
            // 最大騎士力の可視化
            LargestArmyPlayer.isLargestArmy = false;
            // 既に最大騎士力を持っているプレイヤーがいる場合、そのプレイヤーから最大騎士力を剥奪
            LargestArmyPlayer.knightPoints -= 2;

            // 最大騎士力の付与
            LargestArmyPlayer = current;
            // 最大騎士力の可視化
            LargestArmyPlayer.isLargestArmy = true;
            // 最大騎士力に伴う勝利ポイントの加算
            LargestArmyPlayer.knightPoints += 2;
        }
    }

    // 勝利ポイントカードの効果実装
    private void VictoryPointCardPlay()
    {
        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 勝利ポイントの加算
        current.victoryPoints += 1;
    }

    // 街道建設カードの効果実装
    private void RoadBuildingCardPlay()
    {
        // buildMOdeをRoadBuildingに変更して、道を可視化＆建築可能にする
        GameManager.Instance.SetBuildModeRoad();

        // 2本の道を建てることができるようにする
        BuiltRoads = 0;

        // コストを無視させる
        canRoadBuildingCardPlay = true;
    }

    // 発見カードの効果実装
    private void YearOfPlentyCardPlay()
    {

    }

    // 独占カードの効果実装
    private void MonopolyCardPlay()
    {

    }

    // 発展カード処理終了
    public void OnDevCardUseFinished()
    {
        // ターン状態をActionに変更
        TurnManager.Instance.ChangeState(TurnState.Action);
    }
}
