using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class PlayersInfo : MonoBehaviour
{
    public static PlayersInfo Instance { get; private set; }

    private VisualElement[] playerContainers;

    private Label[] PointsLabels;

    private VisualElement root;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        playerContainers = new VisualElement[PlayerManager.Instance.playerCount];
        playerContainers[0] = root.Q<VisualElement>("Player1");
        playerContainers[1] = root.Q<VisualElement>("Player2");
        playerContainers[2] = root.Q<VisualElement>("Player3");
        playerContainers[3] = root.Q<VisualElement>("Player4");

        PointsLabels = new Label[PlayerManager.Instance.playerCount];
        PointsLabels[0] = root.Q<Label>("Player1VictoryPoints");
        PointsLabels[1] = root.Q<Label>("Player2VictoryPoints");
        PointsLabels[2] = root.Q<Label>("Player3VictoryPoints");
        PointsLabels[3] = root.Q<Label>("Player4VictoryPoints");
    }

    // プレイヤーの位置情報をリセットするメソット
    private void ResetPosition()
    {
        List<Player> players = PlayerManager.Instance.players;

        for(int i = 0; i < players.Count && i < playerContainers.Length; i++)
        {
            if(playerContainers[i] != null)
            {
                playerContainers[i].transform.position = Vector3.zero;
            }
            else
            {
                Debug.LogWarning($"playerContainers[{i}] が null です");
            }
        }
    }

    // 現在のターンを確認して、該当プレイヤーを強調するメソット
    public void HighlightPlayer()
    {
        Player player = TurnManager.Instance.GetCurrentPlayer();

        if(player == null)
        {
            Debug.LogWarning("Player取得失敗");
            return;
        }

        ResetPosition();

        if(playerContainers[player.playerID] != null)
        {
            playerContainers[player.playerID].transform.position = new Vector3(-30f, 0f, 0f);
        }
        else
        {
            Debug.LogWarning($"playerContainers[{player.playerID}] が null です");
        }
    }

    // プレイヤーの勝利得点を更新するメソット
    public void UiUpdate()
    {
        List<Player> players = PlayerManager.Instance.players;

        if(players == null || players.Count == 0)
        {
            Debug.LogWarning("Playerがnullです");
            return;
        }

        for(int i = 0; i < players.Count && i < PointsLabels.Length; i++)
        {
            if(PointsLabels[i] != null)
            {
                PointsLabels[i].text = $"Player{i+1}：{players[i].victoryPoints}";
            }
            else
            {
                Debug.LogWarning($"PointsLabels[{i}] が null です");
            }
        }
    }
}
