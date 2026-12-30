using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 2.0f;
    public float resetHeight = 10.0f;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.Translate(Vector2.down * scrollSpeed * Time.deltaTime, Space.World);

        if (transform.position.y <= startPos.y - resetHeight)
        {
            transform.position = startPos;
        }
    }
}
