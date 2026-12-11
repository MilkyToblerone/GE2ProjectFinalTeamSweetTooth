using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(MarchingCubes))]
public class DebrisSpawner : MonoBehaviour
{
    [SerializeField] private float sizeMultiplier = 0.7f;
    [SerializeField] private float massPerVoxel = 0.5f;
    [SerializeField] private float popSpeed = 2f;
    [SerializeField] private int minVoxels = 1;

    [Header("Limits")]
    [SerializeField] private int maxTotal = 30;

    private MarchingCubes terrain;
    private Material terrainMaterial;
    private readonly Queue<GameObject> spawned = new Queue<GameObject>();

    void Awake()
    {
        terrain = GetComponent<MarchingCubes>();
        terrainMaterial = GetComponent<MeshRenderer>().sharedMaterial;
    }

    void OnEnable()  { GetComponent<MarchingCubes>().GroundRemoved += Spawn; }
    void OnDisable() { GetComponent<MarchingCubes>().GroundRemoved -= Spawn; }

    private void Spawn(List<Vector3> removedPoints)
    {
        int count = removedPoints.Count;
        if (count < minVoxels)
            return;

       
        Vector3 center = Vector3.zero;
        foreach (Vector3 p in removedPoints)
            center += p;
        center /= count;

        float spacing = terrain.resolution * transform.lossyScale.x;
        float side = Mathf.Pow(count, 1f / 3f) * spacing * sizeMultiplier;

        GameObject chunk = CreateChunk(center, side);

        Rigidbody rb = chunk.GetComponent<Rigidbody>();
        if (rb == null)
            rb = chunk.AddComponent<Rigidbody>();
        rb.mass = Mathf.Max(0.1f, count * massPerVoxel);
        rb.AddForce(Vector3.up * popSpeed, ForceMode.VelocityChange);

        spawned.Enqueue(chunk);
        while (spawned.Count > maxTotal)
        {
            GameObject old = spawned.Dequeue();
            if (old != null)
                Destroy(old);
        }
    }

    private GameObject CreateChunk(Vector3 position, float side)
    {
        GameObject chunk;
        chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chunk.name = "Ground Chunk";
        chunk.transform.SetPositionAndRotation(position, transform.rotation);
        ChunkValue ChunkValue = chunk.AddComponent<ChunkValue>();
        ChunkValue.GiveValue(side);

        if (terrainMaterial != null) chunk.GetComponent<MeshRenderer>().sharedMaterial = terrainMaterial;
        chunk.transform.localScale = Vector3.one * side;
        return chunk;
    }
}
