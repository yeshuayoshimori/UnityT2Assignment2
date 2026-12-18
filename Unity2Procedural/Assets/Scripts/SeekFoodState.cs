using UnityEngine;

public class SeekFoodState : CreatureState
{
    private IEdible target;

    public SeekFoodState(Creature creature) : base(creature) { }

    public override Creature.State Id => Creature.State.SeekFood;

    public void SetTarget(IEdible food)
    {
        target = food;
    }

    public override void Enter()
    {
        creature.ApplyTint(creature.Species.SeekTint);
    }

    public override void Tick()
    {
        if (!Edible.IsValid(target))
        {
            creature.ChangeState(creature.Wander);
            return;
        }

        creature.MoveTo(target.Position);

        float distance = Vector3.Distance(creature.transform.position, target.Position);
        if (distance <= creature.Species.EatDistance)
        {
            creature.StartEating(target);
        }
    }

    public override void Exit()
    {
        target = null;
    }
}
