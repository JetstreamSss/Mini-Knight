
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    public int maxHealth = 10;

    private int currentHealth;
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        JuiceEffects.Impact(this, strong: true, flash: currentHealth > 0);
        Debug.Log("Босс получил урон! Осталось HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            isDead = true;
            JuiceEffects.Death(transform.position);
            Debug.Log("Босс побеждён!");

            string scene = SceneManager.GetActiveScene().name.ToLower();
            Debug.Log("Текущая сцена: " + scene);

            if (scene == "level3")
            {
                Debug.Log("Загружаю WinScene!");
                JuiceEffects.Win(transform.position);
                JuiceEffects.EndHitStop();
                if (JuiceEffects.HasEffects)
                    StartCoroutine(ShowWinBurst());
                else
                    LoadWinScene();
                return;
            }

            Destroy(gameObject);
        }
    }

    private IEnumerator ShowWinBurst()
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(0.65f);
        LoadWinScene();
    }

    private void LoadWinScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("WinScene");
    }
}
