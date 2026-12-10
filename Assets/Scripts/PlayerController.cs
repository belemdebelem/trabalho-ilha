using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] float walkSpeed = 2f;
    [SerializeField] float runSpeed = 5.3f;
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float gravity = -15f;
    [SerializeField] float minimumHeight = -1.5f;
    CharacterController controller;
    Vector3 velocity;
    Vector3 spawnPoint;
    public bool CanMove { get; set; } = true;

    void Awake() { controller = GetComponent<CharacterController>(); spawnPoint = transform.position; }

    void Update()
    {
        if (!CanMove) return;
        var input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input = Vector2.ClampMagnitude(input, 1f);
        var cameraTransform = Camera.main ? Camera.main.transform : null;
        var cameraForward = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : Vector3.forward;
        var cameraRight = cameraTransform ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : Vector3.right;
        var move = cameraForward * input.y + cameraRight * input.x;
        if (move.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
            controller.Move(move.normalized * (Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed) * Time.deltaTime);
        }
        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space)) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
        if (transform.position.y < minimumHeight) { controller.enabled = false; transform.position = spawnPoint; velocity = Vector3.zero; controller.enabled = true; }
    }

    public void OnFootstep(AnimationEvent evento) { }
    public void OnLand(AnimationEvent evento) { }
}
