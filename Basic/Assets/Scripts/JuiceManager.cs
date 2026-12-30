using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JuiceManager : MonoBehaviour
{
    public static JuiceManager Instance { get; private set; }

    [Header("Camera Shake")]
    public Transform cameraTransform;
    private Vector3 initialCamPos;
    private float shakeTimer;
    private float shakeMagnitude;

    [Header("Screen Flash UI")]
    public Image damageFlashImage;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform != null)
            initialCamPos = cameraTransform.localPosition;
    }

    private void LateUpdate()
    {
        if (shakeTimer > 0f && cameraTransform != null)
        {
            shakeTimer -= Time.unscaledDeltaTime;
            Vector2 offset = Random.insideUnitCircle * shakeMagnitude;
            cameraTransform.localPosition = initialCamPos + new Vector3(offset.x, offset.y, 0f);

            if (shakeTimer <= 0f)
                cameraTransform.localPosition = initialCamPos;
        }
    }

    public void ShakeCamera(float duration, float magnitude)
    {
        shakeTimer = Mathf.Max(shakeTimer, duration);
        shakeMagnitude = Mathf.Max(shakeMagnitude, magnitude);
    }

    public void HitStop(float duration)
    {
        StopCoroutine(nameof(HitStopRoutine));
        StartCoroutine(HitStopRoutine(duration));
    }

    private IEnumerator HitStopRoutine(float duration)
    {
        Time.timeScale = 0.05f;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
    }

    public void TriggerScreenFlash(Color color, float duration)
    {
        if (damageFlashImage == null) return;
        if (flashCoroutine != null) StopCoroutine(flashCoroutine);
        flashCoroutine = StartCoroutine(FlashRoutine(color, duration));
    }

    private IEnumerator FlashRoutine(Color color, float duration)
    {
        damageFlashImage.color = color;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(color.a, 0f, elapsed / duration);
            damageFlashImage.color = new Color(color.r, color.g, color.b, alpha);
            yield return null;
        }
        damageFlashImage.color = new Color(color.r, color.g, color.b, 0f);
    }
}
