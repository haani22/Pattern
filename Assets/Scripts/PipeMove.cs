using UnityEngine;

public class PipeMove : MonoBehaviour
{
    public float moveSpeed = 3.5f;
    public float deadZoneX = -12f;
    public float moveChance = 0.4f;
    public float verticalSpeed = 2f;
    public float verticalRange= 1f;

    private bool isMoving = false;
    private float startY;
    private float timer = 0f;

    void Start ()
    {
      startY = transform.position.y;

      float currentMoveChance = DifficultyManager.Instance != null
      ? DifficultyManager.Instance.PipeMoveChance
      : moveChance;

      if (Random.value < currentMoveChance)
      {
        isMoving = true;
      }
    }

    void Update()
    {
      float speedMult = DifficultyManager.Instance != null
      ? DifficultyManager.Instance.SpeedMultiplier
      : 1f;

      transform.position += Vector3.left * (moveSpeed * speedMult) * Time.deltaTime;

      if (isMoving)
      {
        timer += Time.deltaTime;
        float newY = startY + Mathf.Sin(timer * verticalSpeed) * verticalRange;
        transform.position = new Vector3(transform.position.x, newY, 0f);
      }

      if (transform.position.x < deadZoneX)
      {
        Destroy(gameObject);
      }
    }
}