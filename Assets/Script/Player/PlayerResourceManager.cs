using UnityEngine;
using System.Collections.Generic;

public enum ResourceType
{
    Wood,   // 木材
    Brick,  // レンガ
    Sheep,  // 羊
    Wheat,  // 小麦
    Ore,    // 鉱石
    None,   // 資源なし
}

// 各プレイヤーの資源管理クラス
public class PlayerResourceManager : MonoBehaviour
{
    // 資源の種類とその数量を管理する辞書
    Dictionary<ResourceType, int> resources = new Dictionary<ResourceType, int>();

    private void Awake()
    {
        Inte();
    }

    // 指定した資源を追加するメソッド
    void Inte()
    {
        // すべての資源を初期化
        foreach (ResourceType type in System.Enum.GetValues(typeof(ResourceType)))
        {
            if(type == ResourceType.None) continue;

            resources[type] = 0;
        }
    }

    // 指定した資源の数量を取得するメソッド
    public int Get(ResourceType type)
    {
        return resources[type];
    }

    // 指定した資源を追加するメソッド
    public void Add(ResourceType type, int amount)
    {
        if(type == ResourceType.None) return;

        if(!resources.ContainsKey(type))
        {
            resources[type] = 0;
        }

        resources[type] += amount;
    //    Debug.Log($"{type} +{amount} => {resources[type]}");
    }

    // 指定した資源を削除するメソッド
    public bool Remove(ResourceType type, int amount)
    {
        if(type == ResourceType.None) return false;

        if(!resources.ContainsKey(type))
        {
            Debug.LogError($"{type} が未定義");
            return false;
        }

        if(resources[type] < amount)
        {
            Debug.Log($"{type} が足りません");
            return false;
        }

        resources[type] -= amount;
        return true;
    }

    // テスト用の更新処理（最終的に削除してください）
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log($"木: {Get(ResourceType.Wood)} レンガ: {Get(ResourceType.Brick)} 羊: {Get(ResourceType.Sheep)} 小麦: {Get(ResourceType.Wheat)} 鉱石: {Get(ResourceType.Ore)}");

            /*
            // テスト用全資源数確認
            foreach(var resource in resources)
            {
                Debug.Log($"{resource.Key} : {resource.Value}");
            }
            */
        }

        // 各資源の増加
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Add(ResourceType.Wood, 1);
            Add(ResourceType.Brick, 1);
            Add(ResourceType.Sheep, 1);
            Add(ResourceType.Wheat, 1);
            Add(ResourceType.Ore, 1);

            Debug.Log($"木: {Get(ResourceType.Wood)} レンガ: {Get(ResourceType.Brick)} 羊: {Get(ResourceType.Sheep)} 小麦: {Get(ResourceType.Wheat)} 鉱石: {Get(ResourceType.Ore)}");
        }

        // 各資源の減少
        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            Remove(ResourceType.Wood, 1);
            Remove(ResourceType.Brick, 1);
            Remove(ResourceType.Sheep, 1);
            Remove(ResourceType.Wheat, 1);
            Remove(ResourceType.Ore, 1);

            Debug.Log($"木: {Get(ResourceType.Wood)} レンガ: {Get(ResourceType.Brick)} 羊: {Get(ResourceType.Sheep)} 小麦: {Get(ResourceType.Wheat)} 鉱石: {Get(ResourceType.Ore)}");
        }
    }
}
