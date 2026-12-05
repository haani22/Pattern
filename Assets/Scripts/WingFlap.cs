using UnityEngine;

public class WingFlap : MonoBehaviour
{
    public Sprite[] flapFrames;
    public float framesPerSecond = 10f;

    private SpriteRenderer sr;
    private int currentFrame;
    private float timer;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (flapFrames == null || flapFrames.Length <= 1) return;

        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            timer = 0f;
            currentFrame= (currentFrame + 1) % flapFrames.Length;
            sr.sprite = flapFrames[currentFrame];
        }
    }

    public void SetSkinSprites(Sprite[] newFrames)
    {
        flapFrames = newFrames;
        currentFrame = 0;
        timer = 0f;

        if (sr == null) sr =GetComponent<SpriteRenderer>();

        if (flapFrames != null && flapFrames.Length >0)
        {
            sr.sprite = flapFrames[0];
        }
    }
}