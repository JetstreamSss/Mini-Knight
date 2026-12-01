
using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    private bool collected;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!collected && other.CompareTag("Player"))
        {
            collected = true;
            JuiceEffects.Pickup(transform.position);
            if (CoinManager.Instance != null)
            {
                CoinManager.Instance.AddCoin(transform.position);
            }

            Destroy(gameObject);
        }
    }
}
