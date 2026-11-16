using UnityEngine;

public class Alieniena : MonoBehaviour
{
    private int modo = 0;
    [SerializeField] private int velocidade = 3;
    [SerializeField] private int distancia = 5;
    private Vector2 destino;
    private Vector2 origem;
    private Transform jogador;
    private float paralisadoAte;

    void Start()
    {
        origem = transform.position;
        NovaPosicao();
    }

    void Update()
    {
        if (Time.time < paralisadoAte) return;

        if (modo == 0)
        {
            transform.position = Vector2.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);
            if (Vector2.Distance(transform.position, destino) < 0.1f) NovaPosicao();
        }
        else if (jogador != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, jogador.position, velocidade * Time.deltaTime);
        }
    }

    void NovaPosicao()
    {
        float x = Random.Range(-distancia, distancia);
        float y = Random.Range(-distancia, distancia);
        destino = origem + new Vector2(x, y);
    }

    public void Paralisar(float segundos)
    {
        paralisadoAte = Time.time + segundos;
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            jogador = colisao.transform;
            modo = 1;
        }
    }

    void OnTriggerExit2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player"))
        {
            jogador = null;
            modo = 0;
            NovaPosicao();
        }
    }
}
