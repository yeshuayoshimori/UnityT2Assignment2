using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Food : MonoBehaviour, IEdible
{
    private static readonly List<Food> all = new List<Food>();
    public static IReadOnlyList<Food> All => all;

    public static event Action<Food> AnySpawned;
    public static event Action<Food> AnyRemoved;

    [Tooltip("How much hunger this removes when eaten.")]
    [SerializeField] private float nutrition = 40f;

    [Header("Pop-in")]
    [SerializeField] private float popInDuration = 0.25f;

    [Header("Rotting")]
    [Tooltip("Seconds before the food rots away. 0 = never rots.")]
    [SerializeField] private float lifetime = 30f;
    [SerializeField] private float shrinkDuration = 1f;

    private bool available = true;
    private bool removed;
    private Vector3 fullScale;

    public Vector3 Position => transform.position;
    public bool IsAvailable => available;

    void Awake()
    {
        fullScale = transform.localScale;

        all.Add(this);
        AnySpawned?.Invoke(this);
    }

    IEnumerator Start()
    {
        yield return StartCoroutine(ScaleOverTime(fullScale * 0.01f, fullScale, popInDuration));

        if (lifetime <= 0f)
            yield break;

        yield return new WaitForSeconds(lifetime);

        available = false;
        yield return StartCoroutine(ScaleOverTime(fullScale, Vector3.zero, shrinkDuration));
        Remove();
    }

    public float Consume()
    {
        if (!available) return 0f;

        available = false;
        Remove();
        return nutrition;
    }

    public void Remove()
    {
        if (removed) return;
        removed = true;
        available = false;

        all.Remove(this);
        AnyRemoved?.Invoke(this);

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
        AnyRemoved = null;
    }

    IEnumerator ScaleOverTime(Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / duration);
            transform.localScale = Vector3.Lerp(from, to, t);
            yield return null;
        }
        transform.localScale = to;
    }
}
