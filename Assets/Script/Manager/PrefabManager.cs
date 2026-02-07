using UnityEngine;

public class PrefabManager : MonoBehaviour
{
    public static PrefabManager Instance;

    [Header("建築用オブジェクト")]
    public GameObject housePrefab;
    public GameObject roadPrefab;

    private void Awake()
    {
        Instance = this;
    }
}
