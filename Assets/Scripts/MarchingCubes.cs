using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MarchingCubes : MonoBehaviour
{
    [SerializeField] private int width = 30;
    [SerializeField] private int height = 10;

    public float resolution = 1;
    [SerializeField] float noiseScale = 1;

    [SerializeField] private float heightTresshold = 0.5f;

    [SerializeField] bool visualizeNoise;
    [SerializeField] bool use3DNoise;

    private List<Vector3> vertices = new List<Vector3>();
    private List<int> triangles = new List<int>();
    private float[,,] heights;

    private MeshFilter meshFilter;
    private MeshCollider meshCollider;
    private Mesh mesh;
    public event System.Action<List<Vector3>> GroundRemoved;
    private List<Vector3> removedPoints = new List<Vector3>();

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshCollider = GetComponent<MeshCollider>();

        mesh = new Mesh();
        mesh.indexFormat = IndexFormat.UInt32;
        meshFilter.mesh = mesh;

        SetHeights();
        RebuildMesh();
    }

    void OnDestroy()
    {
        if (mesh != null)
            Destroy(mesh);
    }

    public void ChangeGround(bool isAddingGround, float radius, Vector3 whereToChange)
    {
        if (heights == null || radius <= 0f)
            return;

        Vector3 center = transform.InverseTransformPoint(whereToChange) / resolution;
        float gridRadius = radius / resolution;

        int minX = Mathf.Max(0, Mathf.FloorToInt(center.x - gridRadius - 1));
        int minY = Mathf.Max(0, Mathf.FloorToInt(center.y - gridRadius - 1));
        int minZ = Mathf.Max(0, Mathf.FloorToInt(center.z - gridRadius - 1));
        int maxX = Mathf.Min(width, Mathf.CeilToInt(center.x + gridRadius + 1));
        int maxY = Mathf.Min(height, Mathf.CeilToInt(center.y + gridRadius + 1));
        int maxZ = Mathf.Min(width, Mathf.CeilToInt(center.z + gridRadius + 1));

        removedPoints.Clear();

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                for (int z = minZ; z <= maxZ; z++)
                {
                    float dist = Vector3.Distance(new Vector3(x, y, z), center);

                    if (isAddingGround)
                    {
                        float sphere = Mathf.Clamp01(heightTresshold + (dist - gridRadius) * 0.5f);
                        heights[x, y, z] = Mathf.Min(heights[x, y, z], sphere);
                    }
                    else
                    {
                        float sphere = Mathf.Clamp01(heightTresshold - (dist - gridRadius) * 0.5f);
                        float before = heights[x, y, z];
                        float after = Mathf.Max(before, sphere);
                        heights[x, y, z] = after;

                        if (before <= heightTresshold && after > heightTresshold)
                            removedPoints.Add(transform.TransformPoint(new Vector3(x, y, z) * resolution));
                    }
                }
            }
        }

        RebuildMesh();
        if (!isAddingGround && removedPoints.Count > 0)
            GroundRemoved?.Invoke(removedPoints);
    }

    private void RebuildMesh()
    {
        MarchCubes();

        mesh.Clear();
        mesh.indexFormat = IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        if (meshCollider != null)
        {
            meshCollider.sharedMesh = null;
            meshCollider.sharedMesh = mesh;
        }
    }

    private void SetHeights()
    {
        heights = new float[width + 1, height + 1, width + 1];

        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    if (use3DNoise)
                    {
                        float currentHeight = PerlinNoise3D((float)x / width * noiseScale, (float)y / height * noiseScale, (float)z / width * noiseScale);

                        heights[x, y, z] = currentHeight;
                    }
                    else
                    {
                        float currentHeight = height * Mathf.PerlinNoise(x * noiseScale, z * noiseScale);
                        float distToSufrace;

                        if (y <= currentHeight - 0.5f)
                            distToSufrace = 0f;
                        else if (y > currentHeight + 0.5f)
                            distToSufrace = 1f;
                        else if (y > currentHeight)
                            distToSufrace = y - currentHeight;
                        else
                            distToSufrace = currentHeight - y;

                        heights[x, y, z] = distToSufrace;
                    }
                }
            }
        }
    }

    private float PerlinNoise3D(float x, float y, float z)
    {
        float xy = Mathf.PerlinNoise(x, y);
        float xz = Mathf.PerlinNoise(x, z);
        float yz = Mathf.PerlinNoise(y, z);

        float yx = Mathf.PerlinNoise(y, x);
        float zx = Mathf.PerlinNoise(z, x);
        float zy = Mathf.PerlinNoise(z, y);

        return (xy + xz + yz + yx + zx + zy) / 6;
    }

    private int GetConfigIndex(float[] cubeCorners)
    {
        int configIndex = 0;

        for (int i = 0; i < 8; i++)
        {
            if (cubeCorners[i] > heightTresshold)
            {
                configIndex |= 1 << i;
            }
        }

        return configIndex;
    }

    private void MarchCubes()
    {
        vertices.Clear();
        triangles.Clear();

        float[] cubeCorners = new float[8];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                for (int z = 0; z < width; z++)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        Vector3Int corner = new Vector3Int(x, y, z) + MarchingTable.Corners[i];
                        cubeCorners[i] = heights[corner.x, corner.y, corner.z];
                    }

                    MarchCube(new Vector3(x, y, z), cubeCorners);
                }
            }
        }
    }

    private void MarchCube(Vector3 position, float[] cubeCorners)
    {
        int configIndex = GetConfigIndex(cubeCorners);

        if (configIndex == 0 || configIndex == 255)
        {
            return;
        }

        int edgeIndex = 0;
        for (int t = 0; t < 5; t++)
        {
            for (int v = 0; v < 3; v++)
            {
                int triTableValue = MarchingTable.Triangles[configIndex, edgeIndex];

                if (triTableValue == -1)
                {
                    return;
                }

                Vector3 edgeStart = position + MarchingTable.Edges[triTableValue, 0];
                Vector3 edgeEnd = position + MarchingTable.Edges[triTableValue, 1];

                Vector3 vertex = (edgeStart + edgeEnd) / 2 * resolution;

                vertices.Add(vertex);
                triangles.Add(vertices.Count - 1);

                edgeIndex++;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!visualizeNoise || !Application.isPlaying || heights == null)
        {
            return;
        }

        for (int x = 0; x < width + 1; x++)
        {
            for (int y = 0; y < height + 1; y++)
            {
                for (int z = 0; z < width + 1; z++)
                {
                    Gizmos.color = new Color(heights[x, y, z], heights[x, y, z], heights[x, y, z], 1);
                    Gizmos.DrawSphere(transform.TransformPoint(new Vector3(x, y, z) * resolution), 0.2f * resolution);
                }
            }
        }
    }
}
