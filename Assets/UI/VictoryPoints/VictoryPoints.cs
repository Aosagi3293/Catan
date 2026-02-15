using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class VictoryPoints : MonoBehaviour
{
    public static VictoryPoints Instance { get; private set; }

    private Label[] labels;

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
        InitializeUI();
        UiUpdate();
    }

    private void InitializeUI()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        // 背景クリック貫通
        var bg = root.Q<VisualElement>("VisualElement");
        bg.pickingMode = PickingMode.Ignore;

        labels = new Label[4];
        labels[0] = root.Q<Label>("Player1");
        labels[1] = root.Q<Label>("Player2");
        labels[2] = root.Q<Label>("Player3");
        labels[3] = root.Q<Label>("Player4");
    }

    public void UiUpdate()
    {
        List<Player> players = PlayerManager.Instance.players;

        if(players == null || players.Count == 0)
        {
            Debug.LogWarning("Player list is empty");
            return;
        }

        for(int i = 0; i < players.Count; i++)
        {
            labels[i].text = $"プレイヤー{i+1}：{players[i].victoryPoints}";
        }
    }
}
