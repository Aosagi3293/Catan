using UnityEngine;
using System.Collections.Generic;

public enum BuildingType
{
    None,   // 未建築
    Settlement, // 家
    City    // 街
}

public class Vertex : MonoBehaviour
{
    public int vertexID;
    public Vector3 position;

    public List<HexTile> adjacentTiles = new List<HexTile>();
    public List<Edge> adjacentEdges = new List<Edge>();

    // 建築の状態管理
    public bool isOccupied = false; // 建築状態
    public Player owner = null;    // 所有者プレイヤー
    public BuildingType buildingType = BuildingType.None;   // 現在の建築状態

    Renderer renderer;

    private GameObject currentBuilding; // 現在建っている建物のGameObjectへの参照

    void Start()
    {
        renderer = GetComponent<Renderer>();
    }

    // クリック判定
    private void OnMouseDown()
    {
        if(TurnManager.Instance.gameState == GameState.Result) return;

        // 街道建設待機中は家の建築禁止
        if(TurnManager.Instance.isWaitingRoad) return;

        Player current = TurnManager.Instance.GetCurrentPlayer();

        // 初期配置フェーズ
        if(TurnManager.Instance.isSetupPhase)
        {
            if(!CanBuild(current)) return;

            BuildSettlement();

            Debug.Log("初期配置：家建設（コスト無し）");
            return;
        }

        // 通常ゲームはGameManagerへ
        GameManager.Instance.OnVertexClicked(this);
    }

    // 建築可能判定
    public bool CanBuild(Player p)
    {
        // 既に建物があるなら建築不可
        if(isOccupied) return false;

        // 初期配置中でないことを確認
        if(!TurnManager.Instance.isSetupPhase)
        {
            // 自身の道が頂点につながっていなければ建築不可
            if(!HasOwnRoad(p)) return false;
        }

        // この頂点から繋がっている「道」を知らべる
        foreach(var edge in adjacentEdges)
        {
            // 繋がっている頂点が自身ならa自身でないならbを当てはめる
            Vertex other = edge.a == this ? edge.b : edge.a;

            // 繋がっている頂点に所有者（自身又は他のプレイヤー）がいるなら建築不可
            if(other.isOccupied) return false;
        }

        return true;
    }

    private bool HasOwnRoad(Player p)
    {
        // この地点に集まっている「道」を1本ずつ取り出す
        foreach(var edge in adjacentEdges)
        {
            // その道の持ち主がプレイヤーp（自分）であれば、繋がっていると判断(true)
            if(edge.owner == p) return true;
        }

        return false;
    }

    // 家建築
    public void BuildSettlement()
    {
        isOccupied = true;
        buildingType = BuildingType.Settlement;

        owner = TurnManager.Instance.GetCurrentPlayer();

        // 家の建築数カウント
        owner.settlementCount++;

        if(TurnManager.Instance.gameState == GameState.Setup && owner.settlementCount == 2)
        {
            InitialResourceDistributor.Distribute(this, owner);
        }

        GameObject house = 
            Instantiate(PrefabManager.Instance.housePrefab, transform.position, Quaternion.identity);

        house.GetComponent<Renderer>().material.color = owner.playerColor;

        // 現在建っている建物を更新
        currentBuilding = house;

        // 得点の加算
        owner.victoryPoints += 1;

        // 点数のUI反映
        PlayersInfo.Instance.UiUpdate();

        // 勝利判定
        VictoryManager.Instance.CheckVictory(owner);

        house.transform.SetParent(transform);

        if(TurnManager.Instance.isSetupPhase)
        {
            SetupRoadPlacer.StartRoadPlacement(this);
            TurnManager.Instance.isWaitingRoad = true;
            GameManager.Instance.UpdateHighlight();
        }
    }

    // アップグレード可能判定
    public bool CanUpgrade(Player p)
    {
        // 自身の保有する家ならアップグレード可能
        return owner == p && buildingType == BuildingType.Settlement;
    }

    // アップグレード
    public void UpgradeToCity()
    {
        // ビルドタイプの変更
        buildingType = BuildingType.City;

        // 家を破壊
        foreach (Transform child in transform)
        Destroy(child.gameObject);

        // 街を建設
        GameObject city = 
            Instantiate(PrefabManager.Instance.cityPrefab, transform.position, Quaternion.identity);

        // 街の色をプレイヤーカラーに設定
        city.GetComponent<Renderer>().material.color = owner.playerColor;

        // 現在建っている建物を更新
        currentBuilding = city;

        // 点数の加算
        owner.victoryPoints += 1;

        // 点数のUI反映
        PlayersInfo.Instance.UiUpdate();

        // 勝利判定
        VictoryManager.Instance.CheckVictory(owner);
    }

    public void Show()
    {
        Color color = renderer.material.color;
        color.a = 1f;
        renderer.material.color = color;
    }

    public void Hide()
    {
        Color color = renderer.material.color;
        color.a = 0f;
        renderer.material.color = color;
    }

    public void ResetHighlight()
    {
        Color color = renderer.material.color;
        color.a = 1f;
        renderer.material.color = color;

        // 建物がある場合は色を戻す
        if(currentBuilding != null)
        {
            currentBuilding.GetComponent<Renderer>().material.color = owner.playerColor;
        }
    }

    // ハイライト表示
    public void VertexHighlight(bool canBuild)
    {
        if(buildingType == BuildingType.None)
        {
            // 頂点だけ光らせる
            Color color = renderer.material.color;
            color.a = canBuild ? 1f : 0.2f;
            renderer.material.color = color;
        }
        else
        {
            // 建物を光らせる
            HighlightBuilding(canBuild);
        }
    }

    void HighlightBuilding(bool canBuild)
    {
        if(currentBuilding == null) return;

        Renderer r = currentBuilding.GetComponent<Renderer>();

        if(canBuild)
        {
            r.material.color = Color.yellow;
        }
        else
        {
            r.material.color = owner.playerColor;
        }
    }
}
