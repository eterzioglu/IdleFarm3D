using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveInput : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference pointAction;
    [SerializeField] private InputActionReference pressAction;
    [SerializeField, Range(0.02f, 0.2f)] private float radiusScreenFraction = 0.08f;
    [SerializeField, Range(0f, 0.5f)] private float deadzone = 0.15f;
    [SerializeField] private bool floatingOrigin = true;

    private Vector2 origin;

    public Vector2 Value { get; private set; }

    private void OnEnable()
    {
        moveAction.action.Enable();
        pointAction.action.Enable();
        pressAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        pointAction.action.Disable();
        pressAction.action.Disable();
    }

    private void Update()
    {
        Vector2 v = ReadDrag();

        if (v == Vector2.zero)   // sürükleme yoksa klavye
            v = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);

        Value = v;
    }

    private Vector2 ReadDrag()
    {
        if (pressAction.action.WasPressedThisFrame())
            origin = pointAction.action.ReadValue<Vector2>();   // bastığın yer = merkez

        if (!pressAction.action.IsPressed()) return Vector2.zero;

        Vector2 current = pointAction.action.ReadValue<Vector2>();
        float radius = Screen.height * radiusScreenFraction;
        Vector2 delta = current - origin;

        if (floatingOrigin && delta.magnitude > radius)
        {
            origin = current - delta.normalized * radius;
            delta = current - origin;
        }

        float strength = Mathf.Clamp01(delta.magnitude / radius);
        if (strength < deadzone) return Vector2.zero;

        return delta.normalized * strength;
    }
}