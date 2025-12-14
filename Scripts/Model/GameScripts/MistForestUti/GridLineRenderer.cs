using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridLineRenderer : MonoBehaviour
{
    public int Width = 100;
    public int Height = 100;

    public MeshFilter MeshFilter;
    public MeshRenderer Renderer;

    [ContextMenu("生成模型网格")]
    public void CreateMesh()
    {


        List<Vector3> newVertices = new List<Vector3>
        {
            new Vector3(-Width/2,-Height/2, 0),
            new Vector3(-Width/2, Height/2, 0),
            new Vector3(Width/2, Height/2, 0),
            new Vector3(Width/2,-Height/2, 0)
        };
        List<Vector2> newUV = new List<Vector2>
        {
            new Vector2(0, 0),
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(1, 0)
        };
        int[] newTriangles = { 0, 2, 1, 0, 3, 2 };
        Mesh gridMesh = new Mesh();
        gridMesh.SetVertices(newVertices);
        gridMesh.SetTriangles(newTriangles, 0);
        gridMesh.SetUVs(0, newUV);
        MeshFilter.mesh = gridMesh;
    }
}
