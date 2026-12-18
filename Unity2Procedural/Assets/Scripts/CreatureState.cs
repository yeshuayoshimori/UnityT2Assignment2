public abstract class CreatureState
{
    protected readonly Creature creature;

    protected CreatureState(Creature creature)
    {
        this.creature = creature;
    }

    public abstract Creature.State Id { get; }

    public virtual void Enter() { }
    public virtual void Exit() { }

    public abstract void Tick();
}
