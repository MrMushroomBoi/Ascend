using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour

{

    //Text
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private TMP_Text enemiesKilledText;
    [SerializeField] private TMP_Text scoreText;

    
    public void Setup(float distance, int enemiesKilled, float score)
    {
        gameObject.SetActive(true);

        distanceText.text = "Distance: " + Mathf.FloorToInt(distance) + "M";
        enemiesKilledText.text = "Enemies Killed: " + enemiesKilled;
        scoreText.text = "Score: " + Mathf.FloorToInt(score);
    }

    public void RestartButton()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitButton()
    {
        SceneManager.LoadScene("MainMenu");
    }

}
