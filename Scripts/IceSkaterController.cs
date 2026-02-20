using UnityEngine;

public class IceSkaterController : MonoBehaviour
{
    [Header("Movement")]
    public float acceleration = 80f;
    public float maxSpeed = 50f;
    public float skidTime = 0.5f;           // Time to come to a halt before reversing
    public float jumpForce = 20f;        // vertical jump force

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private float inputX;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = 0f;            // no friction
        rb.freezeRotation = true;

    }

    void Update()
    {
        // Get horizontal input from keyboard or controller
        inputX = Input.GetAxisRaw("Horizontal");

        CheckGrounded();

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            //isGrounded = false;
        }
    }

    void FixedUpdate()
    {

        float currentVelocityX = rb.linearVelocity.x;

        // Check if we need to skid (input is opposite of current movement)
        if (inputX * currentVelocityX < 0f && Mathf.Abs(currentVelocityX) > 0.01f)
        {
            // Calculate the deceleration needed to reach zero in skidTime
            float deceleration = Mathf.Abs(currentVelocityX) / skidTime;

            // Apply deceleration in the opposite direction of velocity
            float skidForce = -Mathf.Sign(currentVelocityX) * deceleration * rb.mass;

            rb.AddForce(new Vector2(skidForce, 0f));

            // Optional: don’t apply normal acceleration until velocity crosses zero
        }
        else if (Mathf.Abs(inputX) > 0.01f)
        {
            // Apply normal acceleration
            rb.AddForce(new Vector2(inputX * acceleration, 0f));
        }

        // Apply horizontal force if input exists
        //if (Mathf.Abs(inputX) > 0.01f)
        //        {
        //            rb.AddForce(new Vector2(inputX * acceleration, 0));
        //        }

        // Clamp speed to maxSpeed
        //        rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocity.x, -maxSpeed, maxSpeed), rb.linearVelocity.y);
        //    }
    }

    void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

}


//using UnityEngine;

//public class IceSkaterController : MonoBehaviour
//{
//    [Header("Movement")]
//    public float acceleration = 80f;
//    public float maxSpeed = 50f;
//    public float skidTime = 0.5f;           // Time to come to a halt before reversing
//    public float jumpForce = 20f;        // vertical jump force

//    [Header("Ground Check")]
//    public Transform groundCheck;
//    public float groundCheckRadius = 0.1f;
//    public LayerMask groundLayer;

//    private Rigidbody2D rb;
//    private float inputX;
//    private bool isGrounded;

//    void Start()
//    {
//        rb = GetComponent<Rigidbody2D>();
//        rb.linearDamping = 0f;            // no friction
//        rb.freezeRotation = true;

//    }

//    void Update()
//    {
//        // Get horizontal input from keyboard or controller
//        inputX = Input.GetAxisRaw("Horizontal");

//        CheckGrounded();

//        // Jump
//        if (Input.GetButtonDown("Jump") && isGrounded)
//        {
//            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

//            //isGrounded = false;
//        }
//    }

//    void FixedUpdate()
//    {

//        float currentVelocityX = rb.linearVelocity.x;

//        // Check if we need to skid (input is opposite of current movement)
//        if (inputX * currentVelocityX < 0f && Mathf.Abs(currentVelocityX) > 0.01f)
//        {
//            // Calculate the deceleration needed to reach zero in skidTime
//            float deceleration = Mathf.Abs(currentVelocityX) / skidTime;

//            // Apply deceleration in the opposite direction of velocity
//            float skidForce = -Mathf.Sign(currentVelocityX) * deceleration * rb.mass;

//            rb.AddForce(new Vector2(skidForce, 0f));

//            // Optional: don’t apply normal acceleration until velocity crosses zero
//        }
//        else if (Mathf.Abs(inputX) > 0.01f)
//        {
//            // Apply normal acceleration
//            rb.AddForce(new Vector2(inputX * acceleration, 0f));
//        }

//        // Apply horizontal force if input exists
//        //if (Mathf.Abs(inputX) > 0.01f)
//        //        {
//        //            rb.AddForce(new Vector2(inputX * acceleration, 0));
//        //        }

//        // Clamp speed to maxSpeed
//        //        rb.linearVelocity = new Vector2(Mathf.Clamp(rb.linearVelocity.x, -maxSpeed, maxSpeed), rb.linearVelocity.y);
//        //    }
//    }

//    void CheckGrounded()
//    {
//        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
//    }

//}
