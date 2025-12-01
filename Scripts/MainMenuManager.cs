using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
  public void PlayButton()
    {
        SceneManager.LoadScene("SampleScene");
    }

  public void ExitButton()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
