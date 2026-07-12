using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public Rigidbody2D RB;
    public float jumpForce;
    private bool isGrounded;
    public Transform groundCheckPoint;
    public LayerMask whatIsGround;
    private Animator anim;
    private SpriteRenderer SR;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        RB.linearVelocity = new Vector2(moveSpeed * Input.GetAxis("Horizontal"), RB.linearVelocity.y);
        isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, .2f, whatIsGround);
        if (Input.GetButtonDown("Jump"))
        {
            if(isGrounded)
            {
                RB.linearVelocity = new Vector2(RB.linearVelocity.x, jumpForce);
            }
        }
        if(RB.linearVelocity.x < 0)
        {
            SR.flipX = true;
        }
        else if (RB.linearVelocity.x > 0)
        {
            SR.flipX = false;
        }
            anim.SetFloat("MoveSpeed", Mathf.Abs(RB.linearVelocity.x));
        anim.SetBool("isGrounded", isGrounded);
    }
}
