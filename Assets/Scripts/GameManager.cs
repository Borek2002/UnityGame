using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    public GameObject startScreen;
    public PlayerController player;
    public ObjectSpawner spawner;

    void Start()
    {
        ShowStartScreen();
    }

    public void StartGame()
    {
        startScreen.SetActive(false);
        Time.timeScale = 1f;
        player.ResetPlayer();
        spawner.Reset();
    }

    public void ShowStartScreen()
    {
        startScreen.SetActive(true);
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
