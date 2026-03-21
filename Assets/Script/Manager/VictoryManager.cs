using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    public static VictoryManager Instance {get; private set;}

    private const int winPoint = 10;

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

    // 勝利判定メソット
    public void CheckVictory(Player player)
    {
        if(player.victoryPoints >= winPoint)
        {
            Debug.Log($"プレイヤー {player.playerID + 1} 勝利！");

            EndGame(player);
        }
    }

    // ゲーム終了処理
    private void EndGame(Player player)
    {
        Debug.Log($"ゲーム終了勝者： {player.playerID + 1}");

        TurnManager.Instance.gameState = GameState.Result;
        ResourcesText.Instance.SetVisible(false);

        // リザルト表示
        ResultUI.Instance.Show(player);

        // 右のUIを非表示
        RightPanelManager.Instance.HideAll();

        // 左のUIを非表示
        LeftButtonsPanel.Instance.HideAll();
    }

}
