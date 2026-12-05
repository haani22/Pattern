using UnityEngine;

public class PlayerFlap : MonoBehaviour
{
    public float flapForce = 7f;
    public GameManager gameManager;
    public GameObject shieldVisual;

    private Rigidbody2D rb;
    public bool isAlive = true;
    private bool hasShield = false;
    private float invincibleTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (shieldVisual != null) shieldVisual.SetActive(false);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        
        if (invincibleTimer > 0f)
        {
            invincibleTimer -= Time.deltaTime;
        }
        if (isAlive && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
    {
        rb.linearVelocity = Vector2.up * flapForce;
        SFXManager.Instance.PlayFlap();
    }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive || invincibleTimer > 0f) return;
        if (hasShield)
        {
            hasShield= false;
            if (shieldVisual != null) shieldVisual.SetActive(false);
            invincibleTimer = 1f;
            rb.linearVelocity = Vector2.up * flapForce;
            SFXManager.Instance.PlayCrash();
            ScreenShake.Instance.Shake();

            PipeMove pipe = collision.gameObject.GetComponentInParent<PipeMove>();
            if (pipe != null) Destroy(pipe.gameObject);

            FlyingHazard bomb = collision.gameObject.GetComponentInParent<FlyingHazard>();
            if (bomb != null) Destroy(bomb.gameObject);
            return;
        }
        isAlive = false;
        gameManager.GameOver();
        SFXManager.Instance.PlayCrash();
        ScreenShake.Instance.Shake();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isAlive && other.CompareTag("ScoreZone"))
        {
            gameManager.AddScore();
            SFXManager.Instance.PlayScore();
        }
        else if (isAlive && other.CompareTag("Coin"))
        {
            gameManager.AddCoin();
            SFXManager.Instance.PlayScore();
            Destroy(other.gameObject);
        }
    else if (isAlive && other.CompareTag("Shield"))
    {
        hasShield = true;
        if (shieldVisual !=null) shieldVisual.SetActive(true);
        SFXManager.Instance.PlayScore();
        Destroy(other.gameObject);
    }
    }
}