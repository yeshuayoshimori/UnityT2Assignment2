using System.Collections;
using TMPro;
using UnityEngine;

public class PopulationHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text creatureCountText;
    [SerializeField] private TMP_Text foodCountText;
    [SerializeField] private TMP_Text averageHungerText;
    [SerializeField] private float hungerRefreshInterval = 0.5f;

    void OnEnable()
    {
        Creature.AnySpawned += HandleCreatureCountChanged;
        Creature.AnyDied += HandleCreatureCountChanged;
        Food.AnySpawned += HandleFoodCountChanged;
        Food.AnyRemoved += HandleFoodCountChanged;

        RefreshCreatureCount();
        RefreshFoodCount();

        StartCoroutine(RefreshHungerLoop());
    }

    void OnDisable()
    {
        Creature.AnySpawned -= HandleCreatureCountChanged;
        Creature.AnyDied -= HandleCreatureCountChanged;
        Food.AnySpawned -= HandleFoodCountChanged;
        Food.AnyRemoved -= HandleFoodCountChanged;
    }

    void HandleCreatureCountChanged(Creature _) => RefreshCreatureCount();
    void HandleFoodCountChanged(Food _) => RefreshFoodCount();

    void RefreshCreatureCount()
    {
        creatureCountText.text = $"Creatures: {Creature.All.Count}";
    }

    void RefreshFoodCount()
    {
        foodCountText.text = $"Food: {Food.All.Count}";
    }

    IEnumerator RefreshHungerLoop()
    {
        WaitForSeconds wait = new WaitForSeconds(hungerRefreshInterval);

        while (true)
        {
            if (Creature.All.Count == 0)
            {
                averageHungerText.text = "Avg hunger: -";
            }
            else
            {
                float total = 0f;
                foreach (Creature creature in Creature.All)
                    total += creature.HungerNormalized;

                averageHungerText.text = $"Avg hunger: {total / Creature.All.Count:P0}";
            }

            yield return wait;
        }
    }
}
