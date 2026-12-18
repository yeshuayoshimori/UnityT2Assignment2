using UnityEngine;

[CreateAssetMenu(fileName = "NewSpecies", menuName = "Simulation/Creature Species")]
public class CreatureSpecies : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Creature";
    [Tooltip("Prefab with Creature + NavMeshAgent.")]
    [SerializeField] private Creature prefab;
    [Tooltip("Each spawned creature picks a random colour from this gradient.")]
    [SerializeField] private Gradient colorRange = new Gradient();

    [Header("Movement")]
    [SerializeField, Min(0f)] private float minSpeed = 2f;
    [SerializeField, Min(0f)] private float maxSpeed = 5f;
    [SerializeField] private float wanderRadius = 10f;
    [SerializeField] private float wanderInterval = 3f;

    [Header("Hunger (0 = full, MaxHunger = starving)")]
    [SerializeField] private float maxHunger = 100f;
    [SerializeField] private float hungerIncreasePerSecond = 2f;
    [SerializeField] private float hungerThresholdToSeekFood = 40f;

    [Header("Perception")]
    [SerializeField] private LayerMask foodLayer;
    [SerializeField] private LayerMask threatLayer;
    [SerializeField] private float foodDetectionRadius = 15f;
    [SerializeField] private float threatDetectionRadius = 10f;
    [SerializeField] private float eatDistance = 1.2f;
    [SerializeField] private float fleeDistance = 12f;

    [Header("Eating & Growth")]
    [Tooltip("Seconds the creature stands still while eating.")]
    [SerializeField] private float eatDuration = 0.6f;
    [SerializeField] private float sizeIncreasePerFood = 0.2f;
    [SerializeField] private float maxVisualScale = 3f;
    [Tooltip("Seconds the grow animation takes.")]
    [SerializeField] private float growDuration = 0.4f;

    [Header("State Tints (multiplied with the creature's colour)")]
    [SerializeField] private Color idleTint = Color.white;
    [SerializeField] private Color seekTint = Color.yellow;
    [SerializeField] private Color fleeTint = Color.red;

    public string DisplayName => displayName;
    public Creature Prefab => prefab;
    public Gradient ColorRange => colorRange;

    public float MinSpeed => minSpeed;
    public float MaxSpeed => maxSpeed;
    public float WanderRadius => wanderRadius;
    public float WanderInterval => wanderInterval;

    public float MaxHunger => maxHunger;
    public float HungerIncreasePerSecond => hungerIncreasePerSecond;
    public float HungerThresholdToSeekFood => hungerThresholdToSeekFood;

    public LayerMask FoodLayer => foodLayer;
    public LayerMask ThreatLayer => threatLayer;
    public float FoodDetectionRadius => foodDetectionRadius;
    public float ThreatDetectionRadius => threatDetectionRadius;
    public float EatDistance => eatDistance;
    public float FleeDistance => fleeDistance;

    public float EatDuration => eatDuration;
    public float SizeIncreasePerFood => sizeIncreasePerFood;
    public float MaxVisualScale => maxVisualScale;
    public float GrowDuration => growDuration;

    public Color IdleTint => idleTint;
    public Color SeekTint => seekTint;
    public Color FleeTint => fleeTint;

    void OnValidate()
    {
        if (maxSpeed < minSpeed) maxSpeed = minSpeed;
        hungerThresholdToSeekFood = Mathf.Clamp(hungerThresholdToSeekFood, 0f, maxHunger);
    }
}
