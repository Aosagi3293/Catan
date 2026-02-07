using UnityEngine;

public class PrefabManager : MonoBehaviour
{
    public static PrefabManager Instance;

    [Header("建築判定可視化用オブジェクト")]
    public GameObject edgePrefab;
    public GameObject vertexPrefab;

    [Header("建築用オブジェクト")]
    public GameObject housePrefab;
    public GameObject roadPrefab;

    private void Awake()
    {
        Instance = this;
    }
}
