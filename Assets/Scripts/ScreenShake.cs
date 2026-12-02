using System.Collections;
using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance;
    private Vector3 originalPos;

    void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition;
    }

    public void Shake(float duration = 0.2f, float strength = 0.25f)
    {
        StopAllCoroutines();
        StartCoroutine(DoShake(duration, strength));
    }

    IEnumerator DoShake(float duration, float strength)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float x =Random.Range(-1f, 1f) * strength;
            float y = Random.Range(-1f, 1f) * strength;
            transform.localPosition = originalPos + new Vector3(x, y, 0f);
            elapsed += Time.unscaledDeltaTime;
            yield return null;

        }
        transform.localPosition = originalPos;
    }
}