using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Creature))]
public class CreatureAnimator : MonoBehaviour
{
    private const string SpeedParam = "Speed";
    private const string IsFleeingParam = "IsFleeing";
    private const string EatParam = "Eat";

    [Tooltip("The Animator on the model child. Leave empty to find it automatically.")]
    [SerializeField] private Animator animator;

    [Tooltip("Smooths Speed changes so legs don't snap between Walk and Run.")]
    [SerializeField] private float speedDampTime = 0.1f;

    private Creature creature;
    private NavMeshAgent agent;

    void Awake()
    {
        creature = GetComponent<Creature>();
        agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void OnEnable()
    {
        creature.StateChanged += HandleStateChanged;
        creature.OnEat.AddListener(HandleEat);
    }

    void OnDisable()
    {
        creature.StateChanged -= HandleStateChanged;
        creature.OnEat.RemoveListener(HandleEat);
    }

    void Update()
    {
        float speed = agent.velocity.magnitude;
        animator.SetFloat(SpeedParam, speed, speedDampTime, Time.deltaTime);
    }

    void HandleStateChanged(Creature who, Creature.State newState)
    {
        bool fleeing = newState == Creature.State.Flee;
        animator.SetBool(IsFleeingParam, fleeing);

        if (fleeing)
            animator.ResetTrigger(EatParam);
    }

    void HandleEat()
    {
        animator.SetTrigger(EatParam);
    }
}
