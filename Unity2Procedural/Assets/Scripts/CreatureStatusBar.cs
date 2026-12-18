using UnityEngine;
using UnityEngine.UI;

public class CreatureStatusBar : MonoBehaviour
{
    [Tooltip("Leave empty to find it on a parent automatically.")]
    [SerializeField] private Creature creature;
    [SerializeField] private Image hungerFill;
    [SerializeField] private Image stateDot;

    [Header("State colours")]
    [SerializeField] private Color wanderColor = Color.green;
    [SerializeField] private Color seekColor = Color.yellow;
    [SerializeField] private Color fleeColor = Color.red;

    void Awake()
    {
        if (creature == null)
            creature = GetComponentInParent<Creature>();
    }

    void OnEnable()
    {
        creature.StateChanged += HandleStateChanged;
    }

    void OnDisable()
    {
        creature.StateChanged -= HandleStateChanged;
    }

    void HandleStateChanged(Creature who, Creature.State newState)
    {
        switch (newState)
        {
            case Creature.State.IdleWander: stateDot.color = wanderColor; break;
            case Creature.State.SeekFood:   stateDot.color = seekColor;   break;
            case Creature.State.Flee:       stateDot.color = fleeColor;   break;
        }
    }

    void LateUpdate()
    {
        hungerFill.fillAmount = creature.HungerNormalized;

        if (Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;
    }
}
