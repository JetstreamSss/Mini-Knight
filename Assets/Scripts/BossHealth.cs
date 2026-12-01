using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    [SerializeField] private EnemyStats stats;
    private int currentHealth;

    private void Awake() => currentHealth = stats.maxHP;

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0)
            return;

        currentHealth -= damage;
        MusicManager.Play(GameSound.Hit);
        JuiceEffects.Impact(this, strong: true, flash: currentHealth > 0);
        if (currentHealth > 0)
            return;

        MusicManager.Play(GameSound.Death);
        JuiceEffects.Death(transform.position);
        if (LevelLoader.Current != null && LevelLoader.Current.ReportBossDefeated())
        {
            JuiceEffects.EndHitStop();
            if (JuiceEffects.HasEffects)
                StartCoroutine(ShowWinBurst());
            else
                SceneManager.LoadScene("WinScene");
            return;
        }

        Destroy(gameObject);
    }

    private IEnumerator ShowWinBurst()
    {
        JuiceEffects.Win(transform.position);
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.65f);
        Time.timeScale = 1f;
        SceneManager.LoadScene("WinScene");
    }
}
