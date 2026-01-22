using UnityEngine;
using System.Collections.Generic;

public enum ResourceType
{
    wood,   // 木材
    brick,  // レンガ
    sheep,  // 羊
    wheat,  // 小麦
    ore,    // 鉱石
    none,   // 資源なし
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
        resources[type] += amount;
    //    Debug.Log($"{type} +{amount} => {resources[type]}");
    }

    // 指定した資源を削除するメソッド
    public bool Remove(ResourceType type, int amount)
    {
        if(resources[type] < amount)
        {
            Debug.Log($"{type} が足りません");
            return false;
        }

        resources[type] -= amount;
    //    Debug.Log($"{type} -{amount} => {resources[type]}");
        return true;
    }

    // テスト用の更新処理（最終的に削除してください）
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.R))
        {
            // テスト用全資源数確認
            foreach(var resource in resources)
            {
                Debug.Log($"{resource.Key} : {resource.Value}");
            }
        }

        // 各資源の増加
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Add(ResourceType.wood, 1);
            Add(ResourceType.brick, 2);
            Add(ResourceType.sheep, 3);
            Add(ResourceType.wheat, 4);
            Add(ResourceType.ore, 5);

            Debug.Log($"木: {Get(ResourceType.wood)} レンガ: {Get(ResourceType.brick)} 羊: {Get(ResourceType.sheep)} 小麦: {Get(ResourceType.wheat)} 鉱石: {Get(ResourceType.ore)}");
        }

        // 各資源の減少
        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            Remove(ResourceType.wood, 1);
            Remove(ResourceType.brick, 2);
            Remove(ResourceType.sheep, 3);
            Remove(ResourceType.wheat, 4);
            Remove(ResourceType.ore, 5);

            Debug.Log($"木: {Get(ResourceType.wood)} レンガ: {Get(ResourceType.brick)} 羊: {Get(ResourceType.sheep)} 小麦: {Get(ResourceType.wheat)} 鉱石: {Get(ResourceType.ore)}");
        }
    }
}
