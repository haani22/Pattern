using UnityEngine;
public class PowerUpMove : MonoBehaviour
{
    public float moveSpeed = 3.5f;
    public float deadZoneX = -12f;
    
    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < deadZoneX)
        {
            Destroy(gameObject);
        }
    }
}