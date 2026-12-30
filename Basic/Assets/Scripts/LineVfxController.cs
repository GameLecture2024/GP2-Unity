using System.Collections;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LineVfxController : MonoBehaviour
{
    public enum EffectType
    {
        LinearLaser,
        LinearLightning,
        CircularLoopRing
    }

    public EffectType effectType = EffectType.LinearLightning;
    public int lightningSegments = 14;
    public float jitterAmount = 0.35f;
    public float beamDuration = 0.25f;

    public int circleSegments = 48;
    public float startRadius = 0.3f;
    public float targetRadius = 2.5f;
    public float expandDuration = 0.4f;
    public bool isPersistentLoop = false;

    private LineRenderer _lr;

    private void Awake()
    {
        _lr = GetComponent<LineRenderer>();
        _lr.alignment = LineAlignment.TransformZ;
        _lr.sortingOrder = 12;
    }

    public void PlayLinear(Vector3 startPos, Vector3 endPos)
    {
        if (_lr == null) _lr = GetComponent<LineRenderer>();
        StopAllCoroutines();
        _lr.loop = false;
        _lr.useWorldSpace = true;
        StartCoroutine(CoPlayLinear(startPos, endPos));
    }

    private IEnumerator CoPlayLinear(Vector3 startPos, Vector3 endPos)
    {
        float elapsed = 0f;
        float initialStartWidth = _lr.startWidth > 0f ? _lr.startWidth : 0.35f;
        float initialEndWidth = _lr.endWidth > 0f ? _lr.endWidth : 0.1f;

        while (elapsed < beamDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / beamDuration);

            if (effectType == EffectType.LinearLaser)
            {
                _lr.positionCount = 2;
                _lr.SetPosition(0, startPos);
                _lr.SetPosition(1, endPos);
            }
            else
            {
                int segCount = Mathf.Max(3, lightningSegments);
                _lr.positionCount = segCount;
                Vector3 dir = endPos - startPos;
                Vector3 normal = new Vector3(-dir.y, dir.x, 0f).normalized;

                for (int i = 0; i < segCount; i++)
                {
                    float step = (float)i / (segCount - 1);
                    Vector3 point = Vector3.Lerp(startPos, endPos, step);
                    if (i > 0 && i < segCount - 1)
                    {
                        float offset = Random.Range(-jitterAmount, jitterAmount) * (1f - t * 0.5f);
                        point += normal * offset;
                    }
                    _lr.SetPosition(i, point);
                }
            }

            _lr.startWidth = Mathf.Lerp(initialStartWidth, 0f, t);
            _lr.endWidth = Mathf.Lerp(initialEndWidth, 0f, t);
            yield return null;
        }

        Destroy(gameObject);
    }

    public void PlayCircularLoop()
    {
        if (_lr == null) _lr = GetComponent<LineRenderer>();
        StopAllCoroutines();
        _lr.loop = true;
        _lr.useWorldSpace = false;
        _lr.positionCount = Mathf.Max(12, circleSegments);
        StartCoroutine(CoPlayCircle());
    }

    private IEnumerator CoPlayCircle()
    {
        float elapsed = 0f;
        float baseWidth = _lr.startWidth > 0f ? _lr.startWidth : 0.15f;
        int segCount = Mathf.Max(12, circleSegments);

        while (isPersistentLoop || elapsed < expandDuration)
        {
            elapsed += Time.deltaTime;
            float t = isPersistentLoop ? 1f : Mathf.Clamp01(elapsed / expandDuration);
            float currentRadius = Mathf.Lerp(startRadius, targetRadius, Mathf.SmoothStep(0f, 1f, t));

            for (int i = 0; i < segCount; i++)
            {
                float angle = (float)i / segCount * Mathf.PI * 2f;
                Vector3 localPos = new Vector3(Mathf.Cos(angle) * currentRadius, Mathf.Sin(angle) * currentRadius, 0f);
                _lr.SetPosition(i, localPos);
            }

            if (!isPersistentLoop)
            {
                float w = Mathf.Lerp(baseWidth, 0f, t);
                _lr.startWidth = w;
                _lr.endWidth = w;
            }

            yield return null;
        }

        if (!isPersistentLoop)
        {
            Destroy(gameObject);
        }
    }
}
