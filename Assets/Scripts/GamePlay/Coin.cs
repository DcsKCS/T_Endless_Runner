using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private CoinData coinData;
    [SerializeField] private Animator animator;
    [SerializeField] private Collider2D coinCollider;
    [SerializeField] private SpriteRenderer spriteRenderer;

    private bool collected;

    private void Awake()
    {
        if (coinData == null)
            return;

        animator.runtimeAnimatorController =
            coinData.animator;
    }

    private void OnEnable()
    {
        collected = false;

        if (coinCollider != null)
            coinCollider.enabled = true;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (!other.CompareTag("Player"))
            return;
        Collect();
    }

    private void Collect()
    {
        collected = true;

        coinCollider.enabled = false;
        spriteRenderer.enabled = false;
        GameManager.Instance.PlaySFX(coinData.collectSFX);
        GameManager.Instance.AddCoin(coinData.value);
    }
}