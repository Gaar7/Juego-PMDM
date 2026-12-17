using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement2D : MonoBehaviour
{
    [SerializeField] private float velocidad = 5f;
    private Vector2 direccion;
    private Vector2 inputActual;

    [SerializeField] private Animator anim;
    private string lastDirection = "Down";

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        HandleAnimations();
    }
    private void FixedUpdate()
    {
        //rb.linearVelocity = direccion * velocidad;
        rb.AddForce (direccion * velocidad);
        Debug.Log($"Input: {inputActual} | Dir: {direccion} | Vel: {rb.linearVelocity}");
    }

    private void HandleAnimations()
    {
        if (anim == null) return;
        string animationName = "";
        if (direccion == Vector2.zero)
            animationName = "Idle";
        else
            animationName = "Sail";
        anim.Play(animationName + lastDirection);
    }
    private Vector2 GetDirection(Vector2 input)
    {
        if(input.y > 0.01f)
        {
            lastDirection = "Up";
            return new Vector2 (0,1);
        } else if (input.y < -0.01f)
        {
            lastDirection = "Down";
            return new Vector2(0, -1);
        } else if (input.x > 0.01f)
        {
            lastDirection = "Right";
            return new Vector2(1, 0);
        } else if (input.x < -0.01f)
        {
            lastDirection = "Left";
            return new Vector2(-1, 0);
        }else{
            return Vector2.zero;
        }
    }

    private void OnMover(InputValue value)
    {
        inputActual = value.Get<Vector2>().normalized;
        direccion = GetDirection(inputActual);
    }
}