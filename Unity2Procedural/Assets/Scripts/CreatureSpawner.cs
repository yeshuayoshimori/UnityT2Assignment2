using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class CreatureSpawner : ClickSpawner
{
    [Header("What to spawn")]
    [SerializeField] private CreatureSpecies species;
    [SerializeField] private WorldGenerator worldGenerator;

    [Header("Events")]
    public UnityEvent<Creature> OnCreatureSpawned;

    public CreatureSpecies Species
    {
        get => species;
        set => species = value;
    }

    protected override bool CanSpawn => worldGenerator == null || worldGenerator.IsGenerated;

    protected override void Spawn(Vector3 groundPoint)
    {
        if (species == null || species.Prefab == null)
        {
            Debug.LogWarning("CreatureSpawner: assign a Species that has a Prefab.", this);
            return;
        }

        if (!NavMesh.SamplePosition(groundPoint, out NavMeshHit navHit, 2f, NavMesh.AllAreas))
        {
            Debug.Log("Clicked point not on NavMesh.");
            return;
        }

        Creature creature = Instantiate(species.Prefab, navHit.position, Quaternion.identity);
        creature.Initialize(species, worldGenerator);

        OnCreatureSpawned?.Invoke(creature);
    }
}
