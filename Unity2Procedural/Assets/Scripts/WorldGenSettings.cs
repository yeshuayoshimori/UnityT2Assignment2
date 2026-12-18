using UnityEngine;

[CreateAssetMenu(fileName = "WorldGenSettings", menuName = "Simulation/World Gen Settings")]
public class WorldGenSettings : ScriptableObject
{
    [Header("World Dimensions")]
    [Min(1)] public int width = 32;
    [Min(1)] public int depth = 32;

    [Header("Noise")]
    [Range(0.01f, 0.5f)] public float scale = 0.1f;
    [Min(1)] public int heightMultiplier = 8;
    [Min(0)] public int waterLevel = 3;

    [Header("Seed")]
    [Tooltip("Tick to get a different world every time. Untick to rebuild the exact same world from 'seed'.")]
    public bool randomSeed = true;
    public int seed = 12345;
}
