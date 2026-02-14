using UnityEngine;
using System.Collections.Generic;

public static class VertexEdgeBuilder
{
    static float vertexYOffset = 0.1f;

    struct VertexKey
    {
        public int x;
        public int z;

        public VertexKey(Vector3 pos, float precision = 1000f)
        {
            x = Mathf.RoundToInt(pos.x * precision);
            z = Mathf.RoundToInt(pos.z * precision);
        }
    }

    public static void Build(
    List<HexTile> tiles,
    List<Vertex> vertices,
    List<Edge> edges)
    {
        vertices.Clear();
        edges.Clear();

        int vertexCounter = 0;

        Dictionary<VertexKey, Vertex> vertexMap = new();

        foreach (HexTile tile in tiles)
        {
            tile.vertices.Clear();

            Vector3[] corners = GetHexVertices(tile.transform.position, tile.Radius);

            foreach (Vector3 pos in corners)
            {
                VertexKey key = new VertexKey(pos);

                if (!vertexMap.TryGetValue(key, out Vertex v))
                {
                    // ---可視化コード---
                    GameObject vObj = 
                        GameObject.Instantiate(PrefabManager.Instance.vertexPrefab);

                    vObj.transform.position = pos;
                    vObj.transform.localScale = Vector3.one * 0.1f;

                    v = vObj.AddComponent<Vertex>();
                    v.position = pos;

                    v.vertexID = vertexCounter;
                    vertexCounter++;

                    vertexMap.Add(key, v);
                    vertices.Add(v);
                }

                tile.vertices.Add(v);
                v.adjacentTiles.Add(tile);
            }
        }

        Dictionary<(int, int), Edge> edgeMap = new();

        foreach (HexTile tile in tiles)
        {
            for (int i = 0; i < 6; i++)
            {
                Vertex a = tile.vertices[i];
                Vertex b = tile.vertices[(i + 1) % 6];

                // 順序統一(重複防止)
                int idA = a.vertexID;
                int idB = b.vertexID;

                var key = idA < idB ? (idA, idB) : (idB, idA);

                if(!edgeMap.TryGetValue(key, out Edge e))
                {
                    e = new Edge
                    {
                        a = a,
                        b = b
                    };

                    edgeMap.Add(key, e);
                    edges.Add(e);

                    // VertexKey & Edgeの接続
                    e.a.adjacentEdges.Add(e);
                    e.b.adjacentEdges.Add(e);

                    // ---可視化コード---
                    GameObject edgeObj = 
                        GameObject.Instantiate(PrefabManager.Instance.edgePrefab);

                    EdgeView view = edgeObj.AddComponent<EdgeView>();

                    // 情報の共有化
                    view.edgeData = e;

                    Vector3 posA = e.a.transform.position;
                    Vector3 posB = e.b.transform.position;

                    edgeObj.transform.position = (posA + posB) / 2f;

                    // 向き調整
                    Vector3 direction = posB - posA;
                    edgeObj.transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

                    // 長さ調整
                    float distance = Vector3.Distance(posA, posB);
                    edgeObj.transform.localScale = new Vector3(0.05f, distance / 2f, 0.05f);

                    // 親設定（任意）
                    edgeObj.transform.parent = e.a.transform.parent;
                }
            }
        }
    }
    
    static Vector3[] GetHexVertices(Vector3 center, float r)
    {
        Vector3[] vertices = new Vector3[6];

        for (int i = 0; i < 6; i++)
        {
            float angle = Mathf.Deg2Rad * (60f * i);

            vertices[i] = new Vector3(
                center.x + r * Mathf.Cos(angle),
                center.y + vertexYOffset,
                center.z + r * Mathf.Sin(angle)
            );
        }

        return vertices;
    }
}