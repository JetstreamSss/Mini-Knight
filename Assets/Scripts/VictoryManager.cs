
using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public int targetCoins = 10;

    private bool victoryShown;

    private void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void CheckVictory(int coins, Vector3? pickupPosition = null)
    {
        if (victoryShown || coins < targetCoins || victoryPanel == null)
            return;

        victoryShown = true;
        JuiceEffects.Win(pickupPosition ?? transform.position);
        JuiceEffects.EndHitStop();
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }
}
