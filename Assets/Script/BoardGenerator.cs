using UnityEngine;
using System.Collections.Generic;

public class BoardGenerator : MonoBehaviour
{
    [SerializeField] private HexTile hexTilePrefab;
    [SerializeField] private float radius = 1f;

    public List<HexTile> tiles = new List<HexTile>();
    public List<Vertex> vertices = new List<Vertex>();
    public List<Edge> edges = new List<Edge>();

    void Start()
    {
        GenerateTiles();
        VertexEdgeBuilder.Build(tiles, vertices, edges);

        Debug.Log($"Tiles: {tiles.Count}, Vertices: {vertices.Count}, Edges: {edges.Count}");
    }

    void GenerateTiles()
    {
        int id = 0;

        int[] rowCounts = { 3, 4, 5, 4, 3 };

        float tileWidth = radius * 2f;
        float tileHeight = Mathf.Sqrt(3f) * radius;

        Quaternion newRotation = Quaternion.Euler(0, 30, 0);    // y軸に30度回転
        transform.rotation = Quaternion.identity * newRotation; // identityに回転を適用

        for (int row = 0; row < rowCounts.Length; row++)
        {
            int cols = rowCounts[row];

            float rowOffsetX = -(cols - 1) * tileWidth * 0.75f / 2f;

            for (int col = 0; col < cols; col++)
            {
                float x = col * tileWidth * 0.75f + rowOffsetX;
                float z = row * tileHeight;

                Vector3 pos = new Vector3(x, 0f, z);

                HexTile tile = Instantiate(hexTilePrefab, pos, transform.rotation, transform);
                tile.Initialize(id, radius);

                tiles.Add(tile);
                id++;
            }
        }
    }
}

