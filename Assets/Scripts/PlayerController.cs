using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class PlayerController : MonoBehaviour
{
    [Header("Velocidades")]
    [SerializeField] float walkSpeed = 2f;
    [SerializeField] float runSpeed = 5.3f;
    [SerializeField] float turnSpeed = 10f;

    [Header("Salto e gravidade")]
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float gravity = -15f;
    [SerializeField] float minimumHeight = -1.5f;

    [Header("Audio (opcional)")]
    [SerializeField, Range(0f, 1f)] float volumeSons = 0.5f;
    [SerializeField] AudioClip[] sonsPasso;
    [SerializeField] AudioClip somAterrissagem;

    [Header("Input (Input System)")]
    public InputActionAsset acoes;

    static readonly int SpeedId = Animator.StringToHash("Speed");
    static readonly int MotionSpeedId = Animator.StringToHash("MotionSpeed");
    static readonly int GroundedId = Animator.StringToHash("Grounded");
    static readonly int JumpId = Animator.StringToHash("Jump");
    static readonly int FreeFallId = Animator.StringToHash("FreeFall");

    CharacterController controller;
    Animator animator;
    AudioSource audioSource;
    Vector3 velocity;
    Vector3 spawnPoint;

    InputAction mover;
    InputAction saltar;
    InputAction correr;

    public bool CanMove { get; set; } = true;

    public Vector3 SpawnPoint
    {
        get => spawnPoint;
        set => spawnPoint = value;
    }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (!audioSource)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        spawnPoint = transform.position;

        var mapa = acoes ? acoes.FindActionMap("Player", false) : null;
        if (mapa == null && InputSystem.actions) mapa = InputSystem.actions.FindActionMap("Player", false);
        if (mapa != null)
        {
            mover = mapa.FindAction("Move", false);
            saltar = mapa.FindAction("Jump", false);
            correr = mapa.FindAction("Sprint", false);
        }
    }

    void OnEnable()
    {
        mover?.Enable();
        saltar?.Enable();
        correr?.Enable();
    }

    void OnDisable()
    {
        mover?.Disable();
        saltar?.Disable();
        correr?.Disable();
    }

    void Update()
    {
        if (!CanMove) return;

        Vector2 input = Vector2.zero;
        bool run = false;
        bool jump = false;

        if (mover != null)
        {
            input = mover.ReadValue<Vector2>();
            run = correr != null && correr.IsPressed();
            jump = saltar != null && saltar.WasPressedThisFrame();
        }
        else
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y += 1f;
                if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y -= 1f;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x += 1f;
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x -= 1f;
                run = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
                jump = keyboard.spaceKey.wasPressedThisFrame;
            }
        }

        input = Vector2.ClampMagnitude(input, 1f);

        var cam = Camera.main;
        Vector3 forward = cam ? Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized : Vector3.forward;
        Vector3 right = cam ? Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized : Vector3.right;
        Vector3 move = forward * input.y + right * input.x;

        if (move.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), turnSpeed * Time.deltaTime);
            float speed = run ? runSpeed : walkSpeed;
            controller.Move(move.normalized * speed * Time.deltaTime);
        }

        if (controller.isGrounded && velocity.y < 0f) velocity.y = -2f;
        if (controller.isGrounded && jump) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        UpdateAnimator();

        if (transform.position.y < minimumHeight) Respawn();
    }

    void UpdateAnimator()
    {
        if (!animator || !animator.runtimeAnimatorController) return;

        float planarSpeed = new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude;
        animator.SetFloat(SpeedId, Mathf.Clamp01(planarSpeed / runSpeed), 0.1f, Time.deltaTime);
        animator.SetFloat(MotionSpeedId, 1f);
        animator.SetBool(GroundedId, controller.isGrounded);
        animator.SetBool(JumpId, !controller.isGrounded && velocity.y > 0f);
        animator.SetBool(FreeFallId, !controller.isGrounded && velocity.y < 0f);
    }

    void Respawn()
    {
        controller.enabled = false;
        transform.position = spawnPoint;
        velocity = Vector3.zero;
        controller.enabled = true;
    }

    public void OnFootstep(AnimationEvent evento)
    {
        if (sonsPasso == null || sonsPasso.Length == 0 || !audioSource) return;
        var clip = sonsPasso[Random.Range(0, sonsPasso.Length)];
        if (clip) audioSource.PlayOneShot(clip, volumeSons);
    }

    public void OnLand(AnimationEvent evento)
    {
        if (somAterrissagem && audioSource) audioSource.PlayOneShot(somAterrissagem, volumeSons);
    }
}
