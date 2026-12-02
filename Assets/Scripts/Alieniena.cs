using UnityEngine;

public class Alieniena : MonoBehaviour
{
    [SerializeField] private float velocidade = 3f;
    [SerializeField] private float distancia = 5f;
    private Rigidbody2D corpo;
    private Animator animador;
    private Transform jogador;
    private Vector2 direcao = Vector2.down;
    private Vector2 patrulha;
    private float proximaMudanca;
    private float paralisadoAte;
    private Vector2 posicaoAnterior;
    private int paredes;

    void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        animador = GetComponent<Animator>();
        posicaoAnterior = corpo.position;
        paredes = LayerMask.GetMask("Paredes");
        velocidade += (PlayerPrefs.GetInt("dificuldade", 1) - 1) * 0.5f;
    }

    void FixedUpdate()
    {
        Vector2 movimento = Vector2.zero;
        if (Time.time >= paralisadoAte)
        {
            if (jogador != null && !Physics2D.Linecast(corpo.position, jogador.position, paredes))
                movimento = ((Vector2)jogador.position - corpo.position).normalized;
            else
            {
                if (Time.time >= proximaMudanca) NovaDirecao();
                movimento = patrulha;
            }
        }
        Vector2 deslocamento = corpo.position - posicaoAnterior;
        posicaoAnterior = corpo.position;
        bool andando = deslocamento.sqrMagnitude > 0.00001f && movimento != Vector2.zero;
        if (andando)
        {
            if (Mathf.Abs(deslocamento.x) > Mathf.Abs(deslocamento.y))
                direcao = new Vector2(Mathf.Sign(deslocamento.x), 0);
            else
                direcao = new Vector2(0, Mathf.Sign(deslocamento.y));
        }
        corpo.linearVelocity = movimento * velocidade;
        animador.SetFloat("eixoX", direcao.x);
        animador.SetFloat("eixoY", direcao.y);
        animador.SetBool("correndo", andando);
    }

    void NovaDirecao()
    {
        Vector2[] opcoes = { Vector2.up, Vector2.down, Vector2.left, Vector2.right, Vector2.zero };
        patrulha = opcoes[Random.Range(0, opcoes.Length)];
        proximaMudanca = Time.time + Random.Range(0.5f, 1.5f);
    }

    public void Paralisar(float segundos)
    {
        paralisadoAte = Time.time + segundos;
    }

    void OnCollisionStay2D(Collision2D colisao)
    {
        if (colisao.gameObject.layer == LayerMask.NameToLayer("Paredes")) proximaMudanca = 0f;
    }

    void OnTriggerEnter2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player")) jogador = colisao.transform;
    }

    void OnTriggerExit2D(Collider2D colisao)
    {
        if (colisao.CompareTag("Player")) jogador = null;
    }
}
