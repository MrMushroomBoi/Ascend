using UnityEngine;

public class RedSlime : MonoBehaviour
{

    //Movement
    public float minForce = 10f;
    public float maxForce = 20f;
    public float minUpwardForce = 5f;
    public float maxUpwardForce = 10f;

    private Rigidbody2D rb;
    private int moveDirection = 1;
    private float moveSpeed;

    //Health
    private float slimeHealth = 2;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Pick random speed and upward inpulse
        moveSpeed = Random.Range(minForce, maxForce);
        float verticalForce = Random.Range(minUpwardForce, maxUpwardForce);

        //Randomly choose left or right direction
        moveDirection = Random.value < 0.5f ? -1 : 1;

        rb.AddForce(new Vector2(moveDirection * moveSpeed, verticalForce), ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
    }

    //Collision
    private void OnCollisionEnter2D(Collision2D collision) {
        //Kill the slime if the slime is hit by the player
        if (collision.gameObject.CompareTag("Player")) {
            //Stop downward knockback
            if(slimeHealth > 1) {
                Vector2 v = rb.linearVelocity;
                if (v.y < 0) v.y = 0;//Prevent downwards push
                rb.linearVelocity = v;
                
            }
            
            slimeHealth--;

            if (slimeHealth <= 0) {
                ScoreManager.instance.AddEnemyKilled();
                Destroy(gameObject);
            }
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
