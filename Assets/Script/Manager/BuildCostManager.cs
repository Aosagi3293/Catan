using UnityEngine;
using System.Collections.Generic;

public enum BuildType
{
    Settlement,
    Road,
    City,
    Development
}

public class BuildCostManager : MonoBehaviour
{
    public static BuildCostManager Instance {get; private set;}

    private Dictionary<BuildType, Dictionary<ResourceType, int>> buildCosts;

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

        InitializeCosts();
    }

    private void InitializeCosts()
    {
        buildCosts = new Dictionary<BuildType, Dictionary<ResourceType, int>>()
        {
            // 家
            {
                BuildType.Settlement,
                new Dictionary<ResourceType, int>()
                {
                    { ResourceType.Wood, 1},
                    { ResourceType.Brick, 1},
                    { ResourceType.Sheep, 1},
                    { ResourceType.Wheat, 1},
                }
            },

            // 道
            {
                BuildType.Road,
                new Dictionary<ResourceType, int>()
                {
                    { ResourceType.Wood, 1},
                    { ResourceType.Brick, 1},
                }
            },

            // 都市
            {
                BuildType.City,
                new Dictionary<ResourceType, int>()
                {
                    { ResourceType.Wheat, 2},
                    { ResourceType.Ore, 3},
                }
            },

            // 発展カード
            {
                BuildType.Development,
                new Dictionary<ResourceType, int>()
                {
                    { ResourceType.Sheep, 1},
                    { ResourceType.Wheat, 1},
                    { ResourceType.Ore, 1},
                }
            }
        };
    }

    // 建築可能判定
    public bool CanBuildCost(Player player, BuildType type)
    {
        var cost = buildCosts[type];

        foreach(var item in cost)
        {
            if(player.resource.Get(item.Key) < item.Value)
            {
                Debug.Log($"資源不足：{item.Key}");

                return false;
            }
        }

        return true;
    }

    // 支払い
    public bool PayCost(Player player, BuildType type)
    {
        if(!CanBuildCost(player, type))
        {
            Debug.Log("支払い不可");
            return false;
        } 

        var cost = buildCosts[type];

        foreach (var item in cost)
        {
            player.RemoveResource(item.Key, item.Value);
        }

        Debug.Log($"{type} コスト支払い完了");
        return true;
    }
}
