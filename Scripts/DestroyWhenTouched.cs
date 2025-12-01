using UnityEngine;
using UnityEngine.EventSystems;

public class DestroyWhenTouched : MonoBehaviour
{
    //Collision
    private void OnCollisionEnter2D(Collision2D collision) {
        //Kill the slime if the slime falls out of bounds
        if (collision.gameObject.CompareTag("Player")) {
            Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("OutOfBounds")) {
            Destroy(gameObject);
        }
    }
}
