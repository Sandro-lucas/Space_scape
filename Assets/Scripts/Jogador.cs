using UnityEngine;
using UnityEngine.InputSystem;

public class Jogador : MonoBehaviour
{
    public int velocidade = 5;
    public Rigidbody2D rig;
    public Animator animador;
    [SerializeField] private AnimatorOverrideController animacoesComBateria;
    private RuntimeAnimatorController animacoesNormais;
    private bool visualCarregando;
    private Vector2 direcao;
    private Vector2 ultimaDirecao = Vector2.down;

    void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        animador = GetComponent<Animator>();
        animacoesNormais = animador.runtimeAnimatorController;
    }

    void Update()
    {
        if (direcao != Vector2.zero) ultimaDirecao = direcao;
        bool carregando = GameManager.instancia != null && GameManager.instancia.EstaCarregandoBateria;
        if (carregando != visualCarregando && animacoesComBateria != null)
        {
            animador.runtimeAnimatorController = carregando ? animacoesComBateria : animacoesNormais;
            visualCarregando = carregando;
        }
        animador.SetFloat("eixoX", ultimaDirecao.x);
        animador.SetFloat("eixoY", ultimaDirecao.y);
        animador.SetBool("correndo", direcao != Vector2.zero);
    }

    void FixedUpdate()
    {
        rig.linearVelocity = direcao.normalized * velocidade;
    }

    public void OnMove(InputAction.CallbackContext input)
    {
        direcao = input.ReadValue<Vector2>();
    }

    void OnTriggerEnter2D(Collider2D obj)
    {
        if (GameManager.instancia == null) return;
        if (obj.CompareTag("orbe"))
        {
            GameManager.instancia.ColetarBateria(obj.gameObject);
        }
        if (obj.CompareTag("Finish")) GameManager.instancia.TrocarDeFase();
    }

    void OnCollisionEnter2D(Collision2D colisao)
    {
        if (GameManager.instancia != null && colisao.collider.GetComponentInParent<Alieniena>() != null)
            GameManager.instancia.Derrota();
    }
}
