using UnityEngine;
using UnityEngine.InputSystem;

public class Jogador : MonoBehaviour
{
    public int velocidade = 5;
    private Vector2 direcao;
    public Rigidbody2D rig;
    public Animator animador;

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
        animador = GetComponent<Animator>();
    }

    void Update()
    {
        if (animador == null) return;
        if (direcao == Vector2.zero)
        {
            animador.SetFloat("eixoX", 0);
            animador.SetFloat("eixoY", -1);
        }
        else
        {
            animador.SetFloat("eixoX", direcao.x);
            animador.SetFloat("eixoY", direcao.y);
        }
        animador.SetBool("correndo", direcao != Vector2.zero);
    }

    void FixedUpdate()
    {
        if (rig != null) rig.linearVelocity = direcao.normalized * velocidade;
    }

    public void OnMove(InputAction.CallbackContext input)
    {
        direcao = input.ReadValue<Vector2>();
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (GameManager.instancia == null) return;

        // A tag antiga fica para os coletaveis que ja estao na cena.
        if (obj.CompareTag("orbe"))
        {
            GameManager.instancia.ColetarOrbe();
            Destroy(obj.gameObject);
        }
        else if (obj.CompareTag("Finish"))
        {
            GameManager.instancia.TrocarDeFase();
        }
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (GameManager.instancia == null) return;
        Alieniena inimigo = colisao.collider.GetComponentInParent<Alieniena>();
        if (inimigo != null) GameManager.instancia.Derrota();
    }
}
