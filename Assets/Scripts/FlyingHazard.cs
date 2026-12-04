using UnityEngine;

public class FlyingHazard : MonoBehaviour
{
    public float speed = 6f;
    public float waveHeight = 1.2f;
    public float waveSpeed = 4f;
    public float deadZoneX = -12f;
    public GameObject explosionPrefab;

    private float startY;
    private float timer = 0f;
    private bool hasExploded = false;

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

   private void OnCollisionEnter2D(Collision2D collision)
   {
        if (collision.gameObject.name !="Player") return;
        if (hasExploded) return;
        hasExploded = true;
        
        if (explosionPrefab != null) 
        {
          GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
          Destroy(explosion, 0.5f);
        }
        Destroy(gameObject);
   }
}