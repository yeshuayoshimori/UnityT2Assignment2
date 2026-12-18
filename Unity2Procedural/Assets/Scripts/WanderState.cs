using UnityEngine;

public class WanderState : CreatureState
{
    private float nextWanderTime;

    public WanderState(Creature creature) : base(creature) { }

    public override Creature.State Id => Creature.State.IdleWander;

    public override void Enter()
    {
        creature.ApplyTint(creature.Species.IdleTint);
        PickNewDestination();
    }

    public override void Tick()
    {
        if (creature.IsHungry && creature.SenseNearestFood(out IEdible food))
        {
            creature.SeekFood.SetTarget(food);
            creature.ChangeState(creature.SeekFood);
            return;
        }

        if (Time.time >= nextWanderTime || creature.HasReachedDestination)
        {
            PickNewDestination();
        }
    }

    void PickNewDestination()
    {
        nextWanderTime = Time.time + creature.Species.WanderInterval;

        Vector3 offset = Random.insideUnitSphere * creature.Species.WanderRadius;
        offset.y = 0f;
        creature.MoveTo(creature.transform.position + offset);
    }
}
