using UnityEngine;
using UnityEngine.InputSystem;

public class DefesaIntimidacao : MonoBehaviour
{
    [SerializeField] private float alcance = 2f;
    [SerializeField] private float recarga = 10f;
    private float proximoUso;

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.qKey.wasPressedThisFrame || Time.time < proximoUso) return;

        Collider2D[] objetos = Physics2D.OverlapCircleAll(transform.position, alcance);
        foreach (Collider2D objeto in objetos)
        {
            Alieniena inimigo = objeto.GetComponentInParent<Alieniena>();
            if (inimigo == null) continue;
            inimigo.Paralisar(4f);
            proximoUso = Time.time + recarga;
            break;
        }
    }
}
