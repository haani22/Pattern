using UnityEngine;

public class WingFlap : MonoBehaviour
{
    public Sprite[] flapFrames;
    public float framesPerSecond = 10f;

    private SpriteRenderer sr;
    private int currentFrame;
    private float timer;

    void Start()
    {
        if (flapFrames == null || flapFrames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            timer = 0f;
            currentFrame = (currentFrame + 1) % flapFrames.Length;
            sr.sprite = flapFrames[currentFrame];
        }
    }
}