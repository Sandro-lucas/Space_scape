using UnityEngine;

// Tiro do jogador: mata o alienigena que acertar e some ao bater em uma parede.
public class ProjetilJogador : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        // ignora o proprio jogador, baterias, portais e a area de deteccao do alienigena
        if (outro.isTrigger || outro.CompareTag("Player")) return;

        Alieniena inimigo = outro.GetComponentInParent<Alieniena>();
        if (inimigo != null) Destroy(inimigo.gameObject);

        Destroy(gameObject);
    }
}
