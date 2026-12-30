using System.Collections;
using UnityEngine;

public class HitFeedback2D : MonoBehaviour
{
    public SpriteRenderer targetRenderer;
    public Color flashColor = Color.white;
    public float flashDuration = 0.08f;
    public Vector3 punchScale = new Vector3(1.18f, 0.85f, 1f);

    private Color originalColor;
    private Vector3 originalScale;
    private Coroutine feedbackRoutine;

    private void Awake()
    {
        if (targetRenderer == null)
            targetRenderer = GetComponent<SpriteRenderer>();

        if (targetRenderer != null)
            originalColor = targetRenderer.color;

        originalScale = transform.localScale;
    }

    public void PlayHitFeedback()
    {
        if (feedbackRoutine != null) StopCoroutine(feedbackRoutine);
        feedbackRoutine = StartCoroutine(FeedbackCoroutine());
    }

    public void PlayRecoil(Vector3 recoilOffset, float recoverSpeed = 18f)
    {
        StopCoroutine(nameof(RecoilCoroutine));
        StartCoroutine(RecoilCoroutine(recoilOffset, recoverSpeed));
    }

    private IEnumerator FeedbackCoroutine()
    {
        if (targetRenderer != null) targetRenderer.color = flashColor;
        transform.localScale = Vector3.Scale(originalScale, punchScale);

        float elapsed = 0f;
        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / flashDuration;
            transform.localScale = Vector3.Lerp(Vector3.Scale(originalScale, punchScale), originalScale, t);
            yield return null;
        }

        if (targetRenderer != null) targetRenderer.color = originalColor;
        transform.localScale = originalScale;
    }

    private IEnumerator RecoilCoroutine(Vector3 recoilOffset, float recoverSpeed)
    {
        Vector3 punched = Vector3.Scale(originalScale, new Vector3(0.92f, 1.12f, 1f));
        transform.localScale = punched;
        while ((transform.localScale - originalScale).sqrMagnitude > 0.0001f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, originalScale, Time.deltaTime * recoverSpeed);
            yield return null;
        }
        transform.localScale = originalScale;
    }
}
