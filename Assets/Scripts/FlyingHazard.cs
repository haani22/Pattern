using UnityEngine;

public class FlyingHazard : MonoBehaviour
{
    public float speed = 6f;
    public float waveHeight = 1.2f;
    public float waveSpeed = 4f;
    public float deadZoneX = -12f;

    private float startY;
    private float timer = 0f;

    void Start()
    {
        startY = transform.position.y;
    }

    void Update()
  {
    timer += Time.deltaTime;

    float newX = transform.position.x - speed * Time.deltaTime;
    float newY =startY + Mathf.Sin(timer * waveSpeed) * waveHeight;
    transform.position = new Vector3(newX, newY, 0f);

    if (transform.position.x <deadZoneX)
    {
        Destroy(gameObject);
       }
     }
   }   