using UnityEngine;

public class BirdTilt : MonoBehaviour
{
    public float maxUpAngle = 25f;
    public float maxDownAngle = -70f;
    public float tiltSmooth = 8f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float targetAngle = Mathf.Clamp(rb.linearVelocity.y * 5f, maxDownAngle, maxUpAngle);
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, tiltSmooth * Time.deltaTime);
    }
}