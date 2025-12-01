using UnityEngine;
using UnityEngine.EventSystems;

public class YellowSlimeBehaviour : MonoBehaviour
{
    [SerializeField] private float minForce = 5f;
    [SerializeField] private float maxForce = 10f;
    private float moveSpeed;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Pick random speed and upward inpulse
        moveSpeed = Random.Range(minForce, maxForce);

        rb.AddForce(new Vector2(0, moveSpeed), ForceMode2D.Impulse);
    }

    // Update is called once per frame
    void Update()
    {
    

    }

    //Collision
    private void OnCollisionEnter2D(Collision2D collision) {
        //Kill the slime if the slime is hit by the player
        if (collision.gameObject.CompareTag("Player")) {
            ScoreManager.instance.AddEnemyKilled();
            Destroy(gameObject);
        }

        //Kill the slime if the slime falls out of bounds
        if (collision.gameObject.CompareTag("OutOfBounds")) {
            Destroy(gameObject);
        }
    }
}
