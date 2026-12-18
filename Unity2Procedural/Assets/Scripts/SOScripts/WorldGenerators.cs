using UnityEngine;

[CreateAssetMenu(fileName = "WorldGenerators", menuName = "Scriptable Objects/WorldGenerators")]
public class WorldGenerators : ScriptableObject
{

    [Header("World Dimensions")]
    [Tooltip("Spooder rules")]
    [SerializeField] private int width = 32;
    [SerializeField] private int depth = 32;

    [Header("Generation Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float scale = 0.1f;

    [SerializeField] private int heightMultiplier = 8;
    [SerializeField] private int waterLevel = 3;

    [Header("Prefabs & Materials")]
    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private Material landMaterial;
    [SerializeField] private Material waterMaterial;


    public int Width => width;
    public int Depth => depth;

    public float Scale => scale;

    public int HeightMultiplier => heightMultiplier;
    public int WaterLevel => waterLevel;

    public GameObject CubePrefab => cubePrefab;
    public Material LandMaterial => landMaterial;
    public Material WaterMaterial => waterMaterial;
}
