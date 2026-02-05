using UnityEngine;
using System.Collections.Generic;

public static class VertexEdgeBuilder
{
    /*
    struct VertexKey
    {
        public Vector3 pos;
        public VertexKey(Vector3 p) { pos = p; }
    }

    public static void Build(
        List<HexTile> tiles,
        List<Vertex> vertices,
        List<Edge> edges)
    {
        vertices.Clear();
        edges.Clear();

        Dictionary<Vector3, Vertex> vertexMap = new();

        foreach (HexTile tile in tiles)
        {
            tile.vertices.Clear();

            Vector3[] corners = GetHexVertices(tile.transform.position, tile.Radius);

            foreach (Vector3 pos in corners)
            {
                if (!vertexMap.TryGetValue(pos, out Vertex v))
                {
                    GameObject obj = new GameObject("Vertex");
                    obj.transform.position = pos;
                    v = obj.AddComponent<Vertex>();
                    v.position = pos;

                    vertexMap.Add(pos, v);
                    vertices.Add(v);

                    GameObject vObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    vObj.transform.position = pos;
                    vObj.transform.localScale = Vector3.one * 0.1f;
                    v = vObj.AddComponent<Vertex>();
                }

                tile.vertices.Add(v);
                v.adjacentTiles.Add(tile);
            }
        }
        */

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

        Dictionary<VertexKey, Vertex> vertexMap = new();

        foreach (HexTile tile in tiles)
        {
            tile.vertices.Clear();

            Vector3[] corners =
                GetHexVertices(tile.transform.position, tile.Radius);

            foreach (Vector3 pos in corners)
            {
                VertexKey key = new VertexKey(pos);

                if (!vertexMap.TryGetValue(key, out Vertex v))
                {
                    GameObject vObj =
                        GameObject.CreatePrimitive(PrimitiveType.Sphere);

                    vObj.transform.position = pos;
                    vObj.transform.localScale = Vector3.one * 0.1f;

                    v = vObj.AddComponent<Vertex>();
                    v.position = pos;

                    vertexMap.Add(key, v);
                    vertices.Add(v);
                }

                tile.vertices.Add(v);
                v.adjacentTiles.Add(tile);
            }
        }

        Dictionary<(Vertex, Vertex), Edge> edgeMap = new();

        foreach (HexTile tile in tiles)
        {
            for (int i = 0; i < 6; i++)
            {
                Vertex a = tile.vertices[i];
                Vertex b = tile.vertices[(i + 1) % 6];

                var key = a.vertexID < b.vertexID ? (a, b) : (b, a);

                if (!edgeMap.ContainsKey(key))
                {
                    Edge e = new Edge { a = key.Item1, b = key.Item2 };
                    edgeMap.Add(key, e);
                    edges.Add(e);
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
                center.y,
                center.z + r * Mathf.Sin(angle)
            );
        }

        return vertices;
    }
}