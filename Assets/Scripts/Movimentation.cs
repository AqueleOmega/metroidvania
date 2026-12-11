using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movimentation : MonoBehaviour
{
    private float moveInput;
    private bool isGrounded;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float Velocidade;
    [SerializeField] private float forceJump;
    [SerializeField] private float distaceRay;
    [SerializeField] private LayerMask layerGround;


    public void InputMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }
    public void InputJump(InputAction.CallbackContext context)
    {
        if (context.performed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, forceJump);
            isGrounded = false;
        }

        //soltou o botão
        if (context.canceled && rb.linearVelocityY > 0f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.5f);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocityX = moveInput * Velocidade;

        if (Physics2D.Raycast(transform.position, Vector2.down, distaceRay, layerGround))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }
}
