
using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    public GameObject victoryPanel;

    private void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void CheckVictory(int coins, Vector3? pickupPosition = null)
    {
        if (LevelLoader.Current != null && LevelLoader.Current.ReportGoal(LevelGoal.CollectCoins, coins))
        {
            MusicManager.Play(GameSound.Win);
            if (victoryPanel != null)
                victoryPanel.SetActive(true);
            JuiceEffects.Win(pickupPosition ?? transform.position);
            JuiceEffects.EndHitStop();
            Time.timeScale = 0f;
        }
    }
}
