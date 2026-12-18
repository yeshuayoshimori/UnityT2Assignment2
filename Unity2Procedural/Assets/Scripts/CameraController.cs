using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference zoomAction;

    [Header("Pan")]
    [SerializeField] private float panSpeed = 15f;

    [Header("Zoom")]
    [SerializeField] private float zoomStep = 2f;
    [SerializeField] private float minHeight = 5f;
    [SerializeField] private float maxHeight = 60f;

    void OnEnable()
    {
        if (moveAction == null || zoomAction == null)
        {
            Debug.LogError("CameraController: assign Move and Zoom actions in the Inspector.", this);
            enabled = false;
            return;
        }

        moveAction.action.Enable();
        zoomAction.action.Enable();
    }

    void Update()
    {
        Pan();
        Zoom();
    }

    void Pan()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        if (input == Vector2.zero) return;

        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 move = forward * input.y + right * input.x;
        transform.position += move * panSpeed * Time.deltaTime;
    }

    void Zoom()
    {
        float scroll = zoomAction.action.ReadValue<float>();
        if (Mathf.Abs(scroll) < 0.01f) return;

        Vector3 target = transform.position + transform.forward * Mathf.Sign(scroll) * zoomStep;

        if (target.y >= minHeight && target.y <= maxHeight)
        {
            transform.position = target;
        }
    }
}
