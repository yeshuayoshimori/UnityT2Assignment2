using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

[RequireComponent(typeof(NavMeshAgent))]
public class Creature : MonoBehaviour
{
    public enum State
    {
        IdleWander,
        SeekFood,
        Flee
    }

    private static readonly List<Creature> all = new List<Creature>();
    public static IReadOnlyList<Creature> All => all;

    public static event System.Action<Creature> AnySpawned;
    public static event System.Action<Creature> AnyDied;

    public event System.Action<Creature, State> StateChanged;

    [Header("Setup")]
    [Tooltip("Only used if this creature is placed in the scene by hand.")]
    [SerializeField] private CreatureSpecies defaultSpecies;
    [Tooltip("The renderer that gets tinted. On a Mixamo model, pick the main body mesh (e.g. Alpha_Surface).")]
    [SerializeField] private Renderer bodyRenderer;
    [Tooltip("The object that grows when eating. On an animated model: the model child (the one with the Animator). Empty = scale the Body Renderer like before.")]
    [SerializeField] private Transform modelRoot;
    [SerializeField] private float fallDeathY = -10f;

    [Header("Events")]
    public UnityEvent<State> OnStateChanged;
    public UnityEvent OnEat;
    public UnityEvent OnStartFlee;
    public UnityEvent OnStopFlee;
    public UnityEvent OnDied;

    private CreatureSpecies species;
    private WorldGenerator world;
    private NavMeshAgent agent;
    private bool initialized;
    private bool dead;

    private Color baseColor = Color.white;
    private float moveSpeed;
    private float hunger;
    private float currentVisualScale = 1f;
    private float displayedScale = 1f;
    private Transform growthTarget;
    private Vector3 growthBaseScale;

    private CreatureState currentState;

    private Coroutine eatRoutine;
    private Coroutine growRoutine;

    public WanderState Wander { get; private set; }
    public SeekFoodState SeekFood { get; private set; }
    public FleeState Flee { get; private set; }

    public CreatureSpecies Species => species;
    public State CurrentState => currentState != null ? currentState.Id : State.IdleWander;
    public float Hunger => hunger;
    public float HungerNormalized => species != null ? hunger / species.MaxHunger : 0f;
    public float MoveSpeed => moveSpeed;
    public bool IsHungry => hunger >= species.HungerThresholdToSeekFood;
    public bool HasReachedDestination => !agent.pathPending && agent.remainingDistance < 0.5f;
    public bool IsEating => eatRoutine != null;

    #region Unity lifecycle

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (bodyRenderer == null)
            bodyRenderer = GetComponentInChildren<Renderer>();

        growthTarget = modelRoot != null ? modelRoot : (bodyRenderer != null ? bodyRenderer.transform : null);
        if (growthTarget != null)
            growthBaseScale = growthTarget.localScale;

        Wander = new WanderState(this);
        SeekFood = new SeekFoodState(this);
        Flee = new FleeState(this);
    }

    void Start()
    {
        if (!initialized)
        {
            if (defaultSpecies == null)
            {
                Debug.LogError($"{name} has no species. Spawn it with a CreatureSpawner or set Default Species.", this);
                enabled = false;
                return;
            }
            Initialize(defaultSpecies, FindFirstObjectByType<WorldGenerator>());
        }

        ChangeState(Wander);
    }

    void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (IsOutOfBounds())
        {
            Kill();
            return;
        }

        UpdateHunger();

        if (currentState != Flee && SenseNearestThreat(out _))
        {
            StopEating();
            ChangeState(Flee);
        }

        if (IsEating)
            return;

        currentState.Tick();
    }

    #endregion

    #region Public API - used by spawner and by the states

    public void Initialize(CreatureSpecies species, WorldGenerator world)
    {
        this.species = species;
        this.world = world;

        moveSpeed = Random.Range(species.MinSpeed, species.MaxSpeed);
        agent.speed = moveSpeed;

        hunger = 0f;
        currentVisualScale = 1f;

        baseColor = species.ColorRange.Evaluate(Random.value);
        ApplyTint(Color.white);

        if (!initialized)
        {
            all.Add(this);
            AnySpawned?.Invoke(this);
        }
        initialized = true;
    }

    public void ChangeState(CreatureState newState)
    {
        if (newState == currentState) return;

        currentState?.Exit();
        currentState = newState;
        currentState.Enter();

        OnStateChanged?.Invoke(currentState.Id);
        StateChanged?.Invoke(this, currentState.Id);
    }

    public void MoveTo(Vector3 target)
    {
        if (!agent.enabled) return;

        if (NavMesh.SamplePosition(target, out NavMeshHit hit, species.WanderRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    public bool SenseNearestFood(out IEdible nearest)
    {
        nearest = null;
        float bestDistSqr = Mathf.Infinity;

        Collider[] hits = Physics.OverlapSphere(transform.position, species.FoodDetectionRadius, species.FoodLayer);
        foreach (Collider hit in hits)
        {
            if (!hit.TryGetComponent(out IEdible edible) || !edible.IsAvailable)
                continue;

            float distSqr = (edible.Position - transform.position).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                nearest = edible;
            }
        }

        return nearest != null;
    }

    public bool SenseNearestThreat(out Transform nearest)
    {
        nearest = null;
        float bestDistSqr = Mathf.Infinity;

        Collider[] hits = Physics.OverlapSphere(transform.position, species.ThreatDetectionRadius, species.ThreatLayer);
        foreach (Collider hit in hits)
        {
            float distSqr = (hit.transform.position - transform.position).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                nearest = hit.transform;
            }
        }

        return nearest != null;
    }

    public void StartEating(IEdible food)
    {
        if (IsEating) return;
        eatRoutine = StartCoroutine(EatRoutine(food));
    }

    public void StopEating()
    {
        if (eatRoutine == null) return;

        StopCoroutine(eatRoutine);
        eatRoutine = null;
        agent.isStopped = false;
    }

    IEnumerator EatRoutine(IEdible food)
    {
        agent.isStopped = true;

        float nutrition = food.Consume();
        hunger = Mathf.Max(0f, hunger - nutrition);
        OnEat?.Invoke();

        currentVisualScale = Mathf.Min(species.MaxVisualScale, currentVisualScale + species.SizeIncreasePerFood);
        GrowTo(currentVisualScale);

        yield return new WaitForSeconds(species.EatDuration);

        agent.isStopped = false;
        eatRoutine = null;
        ChangeState(Wander);
    }

    void GrowTo(float targetScale)
    {
        if (growthTarget == null) return;

        if (growRoutine != null) StopCoroutine(growRoutine);
        growRoutine = StartCoroutine(GrowRoutine(targetScale));
    }

    IEnumerator GrowRoutine(float targetScale)
    {
        float startScale = displayedScale;
        float elapsed = 0f;

        while (elapsed < species.GrowDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / species.GrowDuration;
            displayedScale = Mathf.Lerp(startScale, targetScale, t);
            growthTarget.localScale = growthBaseScale * displayedScale;
            yield return null;
        }

        displayedScale = targetScale;
        growthTarget.localScale = growthBaseScale * displayedScale;
        growRoutine = null;
    }

    public void Kill()
    {
        if (dead) return;
        dead = true;

        all.Remove(this);

        OnDied?.Invoke();
        AnyDied?.Invoke(this);

        Destroy(gameObject);
    }

    void OnDestroy()
    {
        all.Remove(this);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        all.Clear();
        AnySpawned = null;
        AnyDied = null;
    }

    public void ApplyTint(Color tint)
    {
        if (bodyRenderer == null) return;

        Color final = baseColor * tint;
        final.a = 1f;
        bodyRenderer.material.color = final;
    }

    #endregion

    #region Internals

    void UpdateHunger()
    {
        hunger += species.HungerIncreasePerSecond * Time.deltaTime;
        hunger = Mathf.Clamp(hunger, 0f, species.MaxHunger);
    }

    bool IsOutOfBounds()
    {
        if (world != null && !world.Contains(transform.position)) return true;
        return transform.position.y < fallDeathY;
    }

    void OnDrawGizmosSelected()
    {
        CreatureSpecies s = species != null ? species : defaultSpecies;
        if (s == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, s.FoodDetectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, s.ThreatDetectionRadius);
    }

    #endregion
}
