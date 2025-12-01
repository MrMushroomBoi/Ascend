using UnityEngine;

public class AutoMoveLeftAndRight : MonoBehaviour
{

    [SerializeField]
    private float speed;
    [SerializeField]
    private float moveTime;

    private float timer = 0f;
    private int direction = 1;

    // Update is called once per frame
    void Update()
    {
        //Move
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime);

        //Timer for movment time
        timer += Time.deltaTime;

        //When time is up switch directions
        if (timer >= moveTime)
        {
            direction *= -1;
            timer = 0f;
        }
    }
}
