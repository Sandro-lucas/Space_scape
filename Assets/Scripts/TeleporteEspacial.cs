using UnityEngine;

public class TeleporteEspacial : MonoBehaviour
{
    [SerializeField] private Transform destino;
    private static float proximoUso;

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (!obj.CompareTag("Player") || destino == null || Time.time < proximoUso) return;

        proximoUso = Time.time + 1f;
        Rigidbody2D corpo = obj.GetComponent<Rigidbody2D>();
        if (corpo != null)
        {
            corpo.position = destino.position;
            corpo.linearVelocity = Vector2.zero;
        }
        else obj.transform.position = destino.position;
    }
}
