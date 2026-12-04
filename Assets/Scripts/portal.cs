
using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Transform destino;
    [SerializeField] private float cooldown = 1f;

    private static float proximoTeleporte;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (Time.time < proximoTeleporte)
            return;

        if (destino == null)
            return;

        Rigidbody2D rb = other.attachedRigidbody;

        if (rb != null)
        {
            proximoTeleporte = Time.time + cooldown;

            rb.position = destino.position;
            rb.linearVelocity = Vector2.zero;
        }
    }
}
