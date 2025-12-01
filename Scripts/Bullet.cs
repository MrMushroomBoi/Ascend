using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private float bulletSpeed = 10f;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.AddForce(new Vector2(0, bulletSpeed), ForceMode2D.Impulse);

    }

    //Collision
    private void OnCollisionEnter2D(Collision2D collision) {
        //Destroy bullet if it hits the player
        if (collision.gameObject.CompareTag("Player")) {
            Destroy(gameObject);
        }

        //Destroy the bullet if out of bounds
        if (collision.gameObject.CompareTag("OutOfBounds")) {
            Destroy(gameObject);
        }
    }
}
