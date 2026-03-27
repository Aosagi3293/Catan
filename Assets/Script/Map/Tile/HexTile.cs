using UnityEngine;
using System.Collections.Generic;

public class HexTile : MonoBehaviour
{
    public int tileID;  // タイルのID
    public ResourceType resourceType;   // タイルの資源タイプ
    public int numberToken;  // タイルの番号

    [SerializeField] GameObject resourceVisual;

    public List<Vertex> vertices = new List<Vertex>();    // タイルに隣接する建築ポイントのリスト

    public float Radius = 1f;

    public void Initialize(int id, float radius)
    {
        tileID = id;
        Radius = radius;
    }

    // タイルデータを設定するメソッド
    public void SetTileDate(int number, ResourceType type)
    {
        numberToken = number;
        resourceType = type;

        ApplyVisual();

        // タイルの番号が７ならRobberManagerに通知する
        if(numberToken == 7)
        {
            RobberManager.Instance.currentTile = this;
            RobberManager.Instance.SetupRobber();
        }
    }

    public void ApplyVisual()
    {
        var visual = PrefabManager.Instance.Get(resourceType);

        MeshFilter mf = resourceVisual.GetComponent<MeshFilter>();

        MeshRenderer mr = resourceVisual.GetComponent<MeshRenderer>();

        if (visual.mesh != null) mf.mesh = visual.mesh;

        if (visual.material != null) mr.material = visual.material;
    }

    private void OnMouseDown()
    {
        Debug.Log($"タイル ({numberToken}) がクリックされました");
        if(!RobberManager.Instance.isRobberPhase) return;
        {
            RobberManager.Instance.TryMOuseDown(this);
        }
    }
}
