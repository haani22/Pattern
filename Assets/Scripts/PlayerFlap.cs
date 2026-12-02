using UnityEngine;

public class PlayerFlap : MonoBehaviour
{
    public float flapForce = 7f;
    public GameManager gameManager;

    private Rigidbody2D rb;
    public bool isAlive = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isAlive && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
    {
        rb.linearVelocity = Vector2.up * flapForce;
        SFXManager.Instance.PlayFlap();
    }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive) return;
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
    }
}