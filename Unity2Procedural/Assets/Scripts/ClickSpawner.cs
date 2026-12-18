using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public abstract class ClickSpawner : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference spawnAction;
    [SerializeField] private InputActionReference pointAction;

    [Header("Raycast")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float maxRayDistance = 500f;

    [Header("Hold to repeat")]
    [Tooltip("Keep spawning while the button is held.")]
    [SerializeField] private bool repeatWhileHeld = false;
    [SerializeField, Min(0.02f)] private float repeatInterval = 0.15f;

    private Coroutine repeatRoutine;

    protected virtual bool CanSpawn => true;

    protected virtual void OnEnable()
    {
        if (spawnAction == null || pointAction == null)
        {
            Debug.LogError($"{GetType().Name}: assign the Spawn and Point actions in the Inspector.", this);
            enabled = false;
            return;
        }

        spawnAction.action.Enable();
        pointAction.action.Enable();
    }

    protected virtual void Update()
    {
        if (!spawnAction.action.WasPressedThisFrame())
            return;

        if (repeatWhileHeld)
        {
            if (repeatRoutine != null) StopCoroutine(repeatRoutine);
            repeatRoutine = StartCoroutine(RepeatWhileHeld());
        }
        else
        {
            TrySpawnAtPointer();
        }
    }

    IEnumerator RepeatWhileHeld()
    {
        while (spawnAction.action.IsPressed())
        {
            TrySpawnAtPointer();
            yield return new WaitForSeconds(repeatInterval);
        }
        repeatRoutine = null;
    }

    protected bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    protected void TrySpawnAtPointer()
    {
        if (IsPointerOverUI())
            return;

        if (CanSpawn && TryGetPointerGroundHit(out RaycastHit hit))
        {
            Spawn(hit.point);
        }
    }

    protected bool TryGetPointerGroundHit(out RaycastHit hit)
    {
        Camera cam = mainCamera != null ? mainCamera : Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("No camera assigned and no Camera.main found.");
            hit = default;
            return false;
        }

        Ray ray = cam.ScreenPointToRay(pointAction.action.ReadValue<Vector2>());
        return Physics.Raycast(ray, out hit, maxRayDistance, groundMask);
    }

    protected abstract void Spawn(Vector3 groundPoint);
}
