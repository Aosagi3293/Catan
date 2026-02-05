using UnityEngine;
using System.Collections.Generic;

public class BoardBuilder : MonoBehaviour
{
    public HexRingPlacer placer;

    public List<Vertex> vertices = new List<Vertex>();
    public List<Edge> edges = new List<Edge>();

    private void Start()
    {
        BuildBoard();
    }

    private void BuildBoard()
    {
        VertexEdgeBuilder.Build(placer.tiles, vertices, edges);

        Debug.Log($"Tiles: {placer.tiles.Count}, Vertices: {vertices.Count}, Edges: {edges.Count}");
    }
}
