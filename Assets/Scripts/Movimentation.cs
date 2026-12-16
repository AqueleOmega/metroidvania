using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Movimentation : MonoBehaviour
{
    private float moveInput;
    private float lastInput;
    private int jumpAmount;
    private bool isDashing = false;
    private bool canDash = true;

    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float Velocidade;
    [SerializeField] private float forceJump;

    [Header("Dash")]
    [SerializeField] private float forceDash;
    [SerializeField] private float TimeDash;
    [SerializeField] private float cooldownDash;

    [Header("")]
    [SerializeField] private float distaceRay;
    [SerializeField] private LayerMask layerGround;
    public Sprite pulo;
    public Sprite puloDuplo;
    public Sprite Dash;


    public void InputMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }
    public void InputJump(InputAction.CallbackContext context)
    {
        if (isDashing == false)
        {
            if (context.performed && jumpAmount > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, forceJump);

                if (jumpAmount == 2)
                {
                    sr.sprite = pulo;
                }
                else
                {
                    sr.sprite = puloDuplo;
                }

                jumpAmount -= 1;
            }

            //soltou o botão
            if (context.canceled && rb.linearVelocityY > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocityX, rb.linearVelocityY * 0.1f);
            }
        }
    }

    public void InputDash(InputAction.CallbackContext context)
    {
        StartCoroutine(dash());
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        if(isDashing == false)
        {
            rb.linearVelocityX = moveInput * Velocidade;
        }

        if(moveInput != 0)
        {
            lastInput = moveInput;
        }

        if (Physics2D.Raycast(transform.position, Vector2.down, distaceRay, layerGround))
        {
            jumpAmount = 2;
            sr.sprite = pulo;
        }
    }

    IEnumerator dash()
    { 
        if(canDash == true)
        {
            canDash = false;
            isDashing = true;
            sr.sprite = Dash;
            rb.linearVelocityX = forceDash * lastInput;
            rb.linearVelocityY = 0;
            rb.gravityScale = 0;

            yield return new WaitForSeconds(TimeDash);

            rb.linearVelocityX = 0;
            rb.gravityScale = 1.4f;

            isDashing = false;
            StartCoroutine(dashCooldown());
            sr.sprite = pulo;
        }
    }

    IEnumerator dashCooldown()
    {
        yield return new WaitForSeconds(cooldownDash);
        canDash = true;
    }
}
