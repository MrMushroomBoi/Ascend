using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    //Text
    [SerializeField]
    private TMP_Text scoreText;
    [SerializeField]
    private TMP_Text killedText;

    //Distance
    private float distance = 0;
    [SerializeField]
    private float distanceRate;

    //Enemies killed
    private int enemiesKilled = 0;

    //score
    private float score = 0;

    //Player reference
    public PlayerMovement playerRef;

    public DeathScreen deathScreen;

    public static ScoreManager instance;


    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = distance.ToString();
        killedText.text = "Killed: 0";
    }

    // Update is called once per frame
    void Update()
    {
        distance += distanceRate * Time.deltaTime;
        scoreText.text = "Distance: " + Mathf.FloorToInt(distance) + "M";

        if(playerRef.playerHealth == 0)
        {
            score = distance * enemiesKilled;
            Time.timeScale = 0f;
            deathScreen.Setup(distance, enemiesKilled, score);
        }
    }

    public void AddEnemyKilled()
    {
        enemiesKilled++;
        killedText.text = "Killed: " + enemiesKilled;
    }
}
