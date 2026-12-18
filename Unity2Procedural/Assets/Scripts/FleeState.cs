using UnityEngine;

public class FleeState : CreatureState
{
    public FleeState(Creature creature) : base(creature) { }

    public override Creature.State Id => Creature.State.Flee;

    public override void Enter()
    {
        creature.ApplyTint(creature.Species.FleeTint);
        creature.OnStartFlee?.Invoke();
    }

    public override void Tick()
    {
        if (!creature.SenseNearestThreat(out Transform threat))
        {
            creature.ChangeState(creature.Wander);
            return;
        }

        Vector3 away = creature.transform.position - threat.position;
        away.y = 0f;
        away.Normalize();

        creature.MoveTo(creature.transform.position + away * creature.Species.FleeDistance);
    }

    public override void Exit()
    {
        creature.OnStopFlee?.Invoke();
    }
}
