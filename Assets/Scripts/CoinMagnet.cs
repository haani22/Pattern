using UnityEngine;

public class CoinMagnet : MonoBehaviour
{
    public float magnetDuration = 6f;
    public float magnetRadius = 5f;
    public float pullSpeed = 15f;
    public GameObject magnetAura;

    private float magnetTimer = 0f;

    void Start()
    {
        if (magnetAura != null)
        {
            magnetAura.SetActive(false);
        }
    }

    void Update()
    {
        if (magnetTimer > 0f)
    {
        magnetTimer -= Time.deltaTime;
        PullNearbyCoins();

        if (magnetTimer <= 0f && magnetAura != null)
        {
            magnetAura.SetActive(false);
        }
    }
    }
    public void ActiveMagnet()
    {
        magnetTimer = magnetDuration;

        if (magnetAura != null)
        {
            magnetAura.SetActive(true);
        }
    }

    private void PullNearbyCoins()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, magnetRadius);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Coin"))
            {
                hit.transform.position = Vector3.MoveTowards(
                    hit.transform.position,
                    transform.position,
                    pullSpeed * Time.deltaTime
                );
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Magnet"))
        {
            ActiveMagnet();
            Destroy(other.gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color32(255,0, 194, 255);
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}