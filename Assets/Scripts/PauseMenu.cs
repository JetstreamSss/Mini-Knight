using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;

    public void Pause()
    {
        JuiceEffects.EndHitStop();
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        MusicManager.SetPaused(true);
    }

    public void Resume()
    {
        JuiceEffects.EndHitStop();
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        MusicManager.SetPaused(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}