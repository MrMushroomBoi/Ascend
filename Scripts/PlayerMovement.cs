using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //Movement speeds
    private float horizontalMoveSpeed = 15f;
    private float slamForce = 20f;
    private float bounceForce = 20f;

    //Movement checks
    private bool isSlamming = false;
    private bool isBouncing = false;

    //Player health
    public int playerHealth = 3;
    private bool canTakeDamage = true;

    //Start position
    private Vector3 startPosition;
    private bool facingRight = true;

    //Rigidbody
    private Rigidbody2D rb;
    private float moveInput;

    //Animations
    [SerializeField] private Animator animator;

    //Time slow powerup
    [SerializeField] private float slowTimeAmount;
    private float slowTimer;
    private bool isTimeSlow;

    //UI
    public DeathScreen DeathScreen;

    [SerializeField] private GameObject uiHeart1;
    [SerializeField] private GameObject uiHeart2;
    [SerializeField] private GameObject uiHeart3;

    //Audio
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip clockTick;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position; //Get the players starting point

        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        //When space is pressed, slam down
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.S))
        {
            SlamDown();
            isSlamming = true;
        }

        //Slow time powerup
        if (isTimeSlow) {
            slowTimer -= Time.unscaledDeltaTime;//Countdown

            if(slowTimer <= 0f) {
                Time.timeScale = 1f;
                isTimeSlow = false;
            }
        }

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * horizontalMoveSpeed, rb.linearVelocity.y);

        //Flip sprite based on player direction
        if(moveInput > 0 && !facingRight)
        {
            Flip();
        }
        if(moveInput < 0 && facingRight)
        {
            Flip();
        }


        //Stop the player from bouncing past the start position
        if (isBouncing && transform.position.y >= startPosition.y)
        {
            //Stop moving upwards
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            //Push down imidiatly to add gravity
            rb.AddForce(Vector2.down * 1.5f, ForceMode2D.Impulse);

            isBouncing = false;
            isSlamming = false;
            canTakeDamage = true;

        }

        //Update animations
        if (isSlamming)
        {
            animator.SetBool("isAttacking", true);
            animator.SetBool("isBouncing", false);
            animator.SetBool("isFalling", false);
        }
        if (isBouncing)
        {
            animator.SetBool("isBouncing", true);
            animator.SetBool("isAttacking", false);
            animator.SetBool("isFalling", false);
        }
        if (!isBouncing && !isSlamming)
        {
            animator.SetBool("isFalling", true);
            animator.SetBool("isBouncing", false);
            animator.SetBool("isAttacking", false);
        }

        //Ui hearts
        DestroyUIHearts();
    }

    //Collision
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        //if the player slams into the enemy bounce back up
        if (isSlamming && collision.gameObject.CompareTag("Enemy"))
        {

            //Stop downward motion
            rb.linearVelocity = Vector2.zero;

            //Bounce back up
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);

            isSlamming = false;
            isBouncing = true;

            //Play sound
            audioSource.PlayOneShot(deathSound);
        }
        else if(collision.gameObject.CompareTag("Enemy")) //Remove health if the player isnt slamming
        {
            if (canTakeDamage) {
                playerHealth--;
            }

            //Stop downward motion
            rb.linearVelocity = Vector2.zero;

            //Bounce back up
            rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);

            isSlamming = false;
            isBouncing = true;
            canTakeDamage = false;
        }

        //Out of bounds
        if (collision.gameObject.CompareTag("OutOfBounds"))
        {
            playerHealth = 0;
        }

        //Slow time powerup
        if (collision.gameObject.CompareTag("Clock")) {
            SlowTime();
        }

        //Health pickup
        if (collision.gameObject.CompareTag("HealthPickup")) {
            if(playerHealth < 3) {
                playerHealth++;
            }
        }
    }


    //Make the player slam downwards
    void SlamDown()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocityX, 0f);
        rb.AddForce(Vector2.down * slamForce, ForceMode2D.Impulse);
    }

    //Flip character based on players direction of movement 
    void Flip()
    {
        Vector3 currentScale = gameObject.transform.localScale;
        currentScale.x *= -1;
        gameObject.transform.localScale = currentScale;

        facingRight = !facingRight;
    }

    void DestroyUIHearts() {
        if (playerHealth < 3) {
            uiHeart3.SetActive(false);
        }
        if (playerHealth < 2) {
            uiHeart2.SetActive(false);
        }
        if (playerHealth < 1) {
            uiHeart1.SetActive(false);
        }
    }

    void SlowTime() {
        Time.timeScale = 0.5f;
        slowTimer = slowTimeAmount;
        isTimeSlow = true;
        audioSource.PlayOneShot(clockTick);
    }
}
