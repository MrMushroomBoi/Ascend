using UnityEngine;

public class FlyingSlime : MonoBehaviour
{
    //Movement
    [Header("Vertical Movement")]
    [SerializeField] private float minHeight;
    [SerializeField] private float maxHeight;
    [SerializeField] private float upwardSpeed;
    private float targetHeight;
    private bool reachedTop = false;

    [Header("Horizontal Movement")]
    [SerializeField] private float minSideSpeed;
    [SerializeField] private float maxSideSpeed;

    private Rigidbody2D rb;
    private int moveDirection = 1;
    private float moveSpeed;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        rb = GetComponent<Rigidbody2D>();

        //Pick random move speed and height target
        moveSpeed = Random.Range(minSideSpeed, maxSideSpeed);
        targetHeight = transform.position.y + Random.Range(minHeight, maxHeight);

        //Randomly choose left or right direction
        moveDirection = Random.value < 0.5f ? -1 : 1;
    }

    void FixedUpdate() {
        if (!reachedTop) {
            //Move upward until target height is reached
            if(transform.position.y < targetHeight) {
                rb.linearVelocity = new Vector2(0f, upwardSpeed);
            }
            else {
                reachedTop = true;
                rb.linearVelocity = Vector2.zero;//Pause when top is reached
            }
        }
        else {
            rb.linearVelocity = new Vector2(moveSpeed * moveDirection, 0f);//Move left to right
        }
    }

    //Collision
    private void OnCollisionEnter2D(Collision2D collision) {
        //Kill the slime if the slime is hit by the player
        if (collision.gameObject.CompareTag("Player")) {
            Destroy(gameObject);
        }

        //Kill the slime if the slime falls out of bounds
        if (collision.gameObject.CompareTag("OutOfBounds")) {
            Destroy(gameObject);
        }

        //Change direction if hitting into a wall
        if (collision.gameObject.CompareTag("Wall")) {
            moveDirection *= -1;
        }
    }
}
