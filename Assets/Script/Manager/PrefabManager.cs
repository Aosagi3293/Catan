using UnityEngine;
using System.Collections.Generic;

public class PrefabManager : MonoBehaviour
{
    public static PrefabManager Instance;

    public List<ResourceVisual> resourceVisuals;

    Dictionary<ResourceType, ResourceVisual> map;

    [Header("建築判定可視化用オブジェクト")]
    public GameObject edgePrefab;
    public GameObject vertexPrefab;

    [Header("建築用オブジェクト")]
    public GameObject housePrefab;
    public GameObject roadPrefab;
    public GameObject cityPrefab;

    private void Awake()
    {
        Instance = this;

        map = new Dictionary<ResourceType, ResourceVisual>();

        foreach(var v in resourceVisuals)
            map.Add(v.type, v);
    }

    public ResourceVisual Get(ResourceType type)
    {
        return map[type];
    }
}
