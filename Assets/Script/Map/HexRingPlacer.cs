using UnityEngine;
using System.Collections.Generic;

public class HexRingPlacer : MonoBehaviour
{
    public HexTile hexPrefab;
    public float size = 0.5f;

    public List<HexTile> tiles = new List<HexTile>();

    static readonly Vector2Int[] Dir =
    {
        new Vector2Int(0, 0),
        new Vector2Int(1, 0),
        new Vector2Int(1, -1),
        new Vector2Int(0, -1),
        new Vector2Int(-1, 0),
        new Vector2Int(-1, 1),
        new Vector2Int(0, 1),
        new Vector2Int(2, 0),
        new Vector2Int(2, -1),
        new Vector2Int(2, -2),
        new Vector2Int(1, -2),
        new Vector2Int(0, -2),
        new Vector2Int(-1, -1),
        new Vector2Int(-2, 0),
        new Vector2Int(-2, 1),
        new Vector2Int(-2, 2),
        new Vector2Int(-1, 2),
        new Vector2Int(0, 2),
        new Vector2Int(1, 1),
    };
    
    private void Start()
    {
        PlaceCenterAndRing();
    }

    private void PlaceCenterAndRing()
    {
        for(int i = 0; i < Dir.Length; i++)
        {
            PlaceHex(Dir[i].x, Dir[i].y, i); // 必ず中心に隣接する６枚
        }
    }

    private void PlaceHex(int q, int r, int id)
    {
        Vector3 pos = HexToWorld_FlatTop(q, r, size);

        HexTile tile = Instantiate(hexPrefab, pos, Quaternion.identity, transform);
        tile.Initialize(id, size);

        tiles.Add(tile);
    }

    public static Vector3 HexToWorld_FlatTop(int q, int r, float size)
    {
        float x = size * (3f / 2 *q);
        float y = size * (Mathf.Sqrt(3f) * (r + q / 2f));
        return new Vector3(x, 0f, y);
    }
}
