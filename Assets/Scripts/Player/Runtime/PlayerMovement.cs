using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Walking, dashing and aiming of the player.</summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Knockback))]
[RequireComponent(typeof(PlayerStats))]
public class PlayerMovement : MonoBehaviour
{
    private static readonly int MoveXParameter = Animator.StringToHash("moveX");
    private static readonly int MoveYParameter = Animator.StringToHash("moveY");

    // Closer to the character the mouse gives no clear direction.
    private const float MinAimDistance = 0.01f;
    private const float DashStretch = 0.2f;

    [Tooltip("The aim starts here. These are the shoulders, where the weapon holder is.")]
    [SerializeField] private Transform aimPivot;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float dashDuration = 0.2f;
    [Tooltip("Seconds from the end of a dash until the next one.")]
    [SerializeField] private float dashCooldown = 0.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private BodyPicture picture;
    private Knockback knockback;
    private PlayerStats stats;

    private Vector2 walkInput;
    private Vector2 dashDirection;
    private float dashEnd;
    private float nextDashTime;

    public static PlayerMovement Instance { get; private set; }

    /// <summary>The solid body. Its center is below the pivot.</summary>
    public Collider2D Body { get; private set; }

    public Vector2 LastAimDirection { get; private set; } = Vector2.right;
    public bool IsDashing { get; private set; }

    private void Awake()
    {
        // The player lives on between scenes, so a second one from a scene has to go.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        Body = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        picture = BodyPicture.Of(this);
        knockback = GetComponent<Knockback>();
        stats = GetComponent<PlayerStats>();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void OnDisable()
    {
        IsDashing = false;
    }

    private void Update()
    {
        // The character stands still, including its aim, while a menu has stopped the game.
        if (GamePause.IsPaused || InputManager.Instance == null)
        {
            return;
        }

        if (stats.IsDead)
        {
            StandStill();
            return;
        }

        PlayerControls controls = InputManager.Instance.Controls;
        walkInput = controls.Movement.Move.ReadValue<Vector2>();
        UpdateAim();

        if (IsDashing && Time.time >= dashEnd)
        {
            EndDash();
        }

        if (!IsDashing)
        {
            animator.SetFloat(MoveXParameter, walkInput.x);
            animator.SetFloat(MoveYParameter, walkInput.y);

            if (Time.time >= nextDashTime && controls.Movement.Dash.WasPressedThisFrame())
            {
                StartDash();
            }
        }
    }

    private void FixedUpdate()
    {
        if (IsDashing)
        {
            rb.linearVelocity = dashDirection * dashSpeed;
        }
        else if (!knockback.gettingKnockedBack)
        {
            rb.MovePosition(rb.position + walkInput * (stats.Get(StatType.MoveSpeed) * Time.fixedDeltaTime));
        }
    }

    private void StandStill()
    {
        walkInput = Vector2.zero;
        if (IsDashing)
        {
            EndDash();
        }
    }

    private void StartDash()
    {
        // Without a walking direction the dash goes where the player aims.
        dashDirection = walkInput != Vector2.zero ? walkInput.normalized : LastAimDirection;
        dashEnd = Time.time + dashDuration;
        IsDashing = true;
        AudioPlayer.Play(Sound.Dash);
        knockback.ResetState();
        stats.TriggerInvincibility(dashDuration);

        // Longer in the direction of the dash.
        bool isSideways = Mathf.Abs(dashDirection.x) >= Mathf.Abs(dashDirection.y);
        picture.Squash(isSideways ? DashStretch : -DashStretch);
    }

    private void EndDash()
    {
        IsDashing = false;
        nextDashTime = Time.time + dashCooldown;
        rb.linearVelocity = Vector2.zero;
    }

    /// <summary>Where a spell should land: at the mouse, or at the enemy that the stick points to.</summary>
    public Vector2 GetSpellTarget()
    {
        return ActiveInput.IsGamepad ? StickAim.FindTarget(aimPivot.position, LastAimDirection) : GetMousePoint();
    }

    // Without the right stick the character looks where it walks.
    private Vector2 GetStickAim()
    {
        Vector2 stick = InputManager.Instance.Controls.Combat.Aim.ReadValue<Vector2>();
        return stick != Vector2.zero ? stick : walkInput;
    }

    private Vector2 GetMousePoint()
    {
        return Mouse.current != null && Camera.main != null
            ? (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue())
            : (Vector2)aimPivot.position + LastAimDirection;
    }

    private void UpdateAim()
    {
        Vector2 aim = ActiveInput.IsGamepad ? GetStickAim() : GetMousePoint() - (Vector2)aimPivot.position;
        if (aim.magnitude < MinAimDistance)
        {
            return;
        }

        LastAimDirection = aim.normalized;
        if (Mathf.Abs(aim.x) >= MinAimDistance)
        {
            picture.Renderer.flipX = aim.x < 0f;
        }
    }
}
