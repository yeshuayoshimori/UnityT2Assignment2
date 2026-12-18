using UnityEngine;

public class FoodSpawner : ClickSpawner
{
    [Header("What to spawn")]
    [SerializeField] private Food foodPrefab;
    [SerializeField] private float heightOffset = 0.1f;

    protected override void Spawn(Vector3 groundPoint)
    {
        if (foodPrefab == null)
        {
            Debug.LogWarning("Food prefab not assigned on FoodSpawner.", this);
            return;
        }

        Instantiate(foodPrefab, groundPoint + Vector3.up * heightOffset, Quaternion.identity);
    }
}
