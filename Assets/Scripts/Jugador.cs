using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerMovement2D : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Viento (opcional)")]
    [SerializeField] private float windInfluence = 1f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lastMoveDir = Vector2.down; // Dirección inicial por defecto
    private Vector2 currentWindVelocity;

    // Hash de parámetros del Animator para evitar strings repetidos
    private static readonly int MoveXHash = Animator.StringToHash("MoveX");
    private static readonly int MoveYHash = Animator.StringToHash("MoveY");
    private static readonly int LastMoveXHash = Animator.StringToHash("LastMoveX");
    private static readonly int LastMoveYHash = Animator.StringToHash("LastMoveY");
    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    public Vector2 LastMoveDir => lastMoveDir;
    public bool IsMoving => moveInput.sqrMagnitude > 0.01f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Recomendado en top-down 2D para evitar que el barco gire por colisiones
        rb.freezeRotation = true;
        rb.gravityScale = 0f;
    }

    private void Update()
    {
        ReadInput();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        Vector2 playerVelocity = moveInput * moveSpeed;
        Vector2 windVelocity = currentWindVelocity * windInfluence;

        rb.linearVelocity = playerVelocity + windVelocity;
    }

    /// <summary>
    /// Permite que el sistema externo de viento actualice el efecto sobre este barco.
    /// </summary>
    public void SetWindVelocity(Vector2 windVel)
    {
        currentWindVelocity = windVel;
    }

    private void ReadInput()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        // Priorizamos un eje o normalizamos diagonal para no ir más rápido en diagonal
        moveInput = new Vector2(x, y);
        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        if (moveInput.sqrMagnitude > 0.01f)
        {
            // Normalizamos a dirección cardinal dominante para las 4 vistas del sprite
            lastMoveDir = GetDominantCardinalDirection(moveInput);
        }
    }

    private Vector2 GetDominantCardinalDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return dir.x > 0 ? Vector2.right : Vector2.left;
        }
        else
        {
            return dir.y > 0 ? Vector2.up : Vector2.down;
        }
    }

    private void UpdateAnimator()
    {
        bool moving = IsMoving;

        animator.SetBool(IsMovingHash, moving);
        animator.SetFloat(MoveXHash, moveInput.x);
        animator.SetFloat(MoveYHash, moveInput.y);
        animator.SetFloat(LastMoveXHash, lastMoveDir.x);
        animator.SetFloat(LastMoveYHash, lastMoveDir.y);
    }
}