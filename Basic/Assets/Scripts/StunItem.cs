using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class StunItem : MonoBehaviour
{
    [Header("스턴 지속 시간(초)")]
    public float stunDuration = 2f;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController2D player = collision.GetComponent<PlayerController2D>();
        if (player != null)
        {
            player.Stun(stunDuration);
            Destroy(gameObject);
        }
    }
}
