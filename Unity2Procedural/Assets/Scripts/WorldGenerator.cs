using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.Events;

public class WorldGenerator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshSurface navMesh;
    [Tooltip("The preset asset. At runtime we work on a COPY of it (see Awake).")]
    [SerializeField] private WorldGenSettings settings;

    [Header("Prefabs & Materials")]
    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private Material landMaterial;
    [SerializeField] private Material waterMaterial;

    [Header("Time-slicing")]
    [SerializeField, Min(1)] private int cubesPerFrame = 250;

    [Header("Events (Inspector)")]
    public UnityEvent OnWorldGenerated;

    public event System.Action GenerationStarted;
    public event System.Action<float> GenerationProgress;
    public event System.Action GenerationCompleted;

    private WorldGenSettings runtimeSettings;
    private float offsetX;
    private float offsetZ;
    private Coroutine generateRoutine;

    public WorldGenSettings RuntimeSettings => runtimeSettings;
    public int Width => runtimeSettings.width;
    public int Depth => runtimeSettings.depth;
    public int Seed { get; private set; }
    public bool IsGenerated { get; private set; }
    public float Progress { get; private set; }

    public bool Contains(Vector3 worldPosition)
    {
        return worldPosition.x >= -0.5f && worldPosition.x <= Width - 0.5f &&
               worldPosition.z >= -0.5f && worldPosition.z <= Depth - 0.5f;
    }

    void Awake()
    {
        if (settings != null)
            runtimeSettings = Instantiate(settings);
    }

    void Start()
    {
        Regenerate();
    }

    [ContextMenu("Regenerate")]
    public void Regenerate()
    {
        if (cubePrefab == null || runtimeSettings == null)
        {
            Debug.LogError("WorldGenerator needs a Cube Prefab and a WorldGenSettings asset.", this);
            return;
        }

        if (generateRoutine != null) StopCoroutine(generateRoutine);
        generateRoutine = StartCoroutine(GenerateWorldRoutine());
    }

    IEnumerator GenerateWorldRoutine()
    {
        IsGenerated = false;
        Progress = 0f;
        GenerationStarted?.Invoke();
        GenerationProgress?.Invoke(0f);

        ClearWorld();
        yield return null;

        PickSeed();

        int totalColumns = Width * Depth;
        int columnsDone = 0;
        int cubesThisFrame = 0;

        for (int x = 0; x < Width; x++)
        {
            for (int z = 0; z < Depth; z++)
            {
                int height = Mathf.Max(0, CalculateHeight(x, z));
                cubesThisFrame += SpawnColumn(x, z, height);
                columnsDone++;

                if (cubesThisFrame >= cubesPerFrame)
                {
                    cubesThisFrame = 0;
                    Progress = (float)columnsDone / totalColumns;
                    GenerationProgress?.Invoke(Progress);
                    yield return null;
                }
            }
        }

        navMesh.BuildNavMesh();

        Progress = 1f;
        IsGenerated = true;
        generateRoutine = null;

        GenerationProgress?.Invoke(1f);
        GenerationCompleted?.Invoke();
        OnWorldGenerated?.Invoke();
    }

    void ClearWorld()
    {
        foreach (Creature creature in new List<Creature>(Creature.All))
            creature.Kill();

        foreach (Food food in new List<Food>(Food.All))
            food.Remove();

        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);
    }

    void PickSeed()
    {
        Seed = runtimeSettings.randomSeed ? Random.Range(int.MinValue, int.MaxValue) : runtimeSettings.seed;

        System.Random rng = new System.Random(Seed);
        offsetX = (float)rng.NextDouble() * 1000f;
        offsetZ = (float)rng.NextDouble() * 1000f;
    }

    int CalculateHeight(int x, int z)
    {
        float sampleX = (x + offsetX) * runtimeSettings.scale;
        float sampleZ = (z + offsetZ) * runtimeSettings.scale;

        float noise = Mathf.PerlinNoise(sampleX, sampleZ);
        return Mathf.RoundToInt(noise * runtimeSettings.heightMultiplier);
    }

    int SpawnColumn(int x, int z, int height)
    {
        int count = 0;

        for (int y = 0; y <= height; y++)
        {
            SpawnCube(new Vector3Int(x, y, z), CubeData.Type.Land, landMaterial);
            count++;
        }

        for (int y = height + 1; y <= runtimeSettings.waterLevel; y++)
        {
            SpawnCube(new Vector3Int(x, y, z), CubeData.Type.Water, waterMaterial);
            count++;
        }

        return count;
    }

    void SpawnCube(Vector3Int position, CubeData.Type type, Material material)
    {
        GameObject cube = Instantiate(cubePrefab, position, Quaternion.identity, transform);

        CubeData data = cube.AddComponent<CubeData>();
        data.Init(position, type);

        if (material != null && cube.TryGetComponent(out Renderer rend))
        {
            rend.sharedMaterial = material;
        }
    }
}
