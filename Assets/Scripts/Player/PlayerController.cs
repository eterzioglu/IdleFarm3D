using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerMoveInput))]
public class PlayerController : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("speed");

    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float turnSpeed = 15f;
    [SerializeField] private Animator animator;

    private CharacterController controller;
    private PlayerMoveInput input;
    private Transform cam;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerMoveInput>();
        cam = Camera.main.transform;
    }

    private void Update()
    {
        Vector2 v = input.Value;

        if(v.magnitude > 0.01f) v.Normalize();
        
        animator.SetFloat(SpeedHash, v.magnitude, 0.01f, Time.deltaTime);
        Vector3 fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 dir = fwd * v.y + right * v.x;

        controller.SimpleMove(dir * moveSpeed);

        if (dir.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
        }   
    }
}