using UnityEngine;
using System.Collections.Generic;

public class BoardBuilder : MonoBehaviour
{
    // シングルトンの実装
    public static BoardBuilder Instance {get; private set;}

    public HexRingPlacer placer;

    public List<Vertex> vertices = new List<Vertex>();
    public List<Edge> edges = new List<Edge>();

    private void Awake()
    {
        // If文でInstanceがnullでない、かつInstanceが自分自身でない場合はインスタンスを破壊する
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // そうでなければInstanceに自分自身を代入する
        Instance = this;
    }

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
