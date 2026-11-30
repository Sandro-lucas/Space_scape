using UnityEngine;
using UnityEngine.InputSystem;

// Faz o jogador atirar.
// Espaco: atira na direcao em que o jogador esta andando (ou andou por ultimo).
// Botao esquerdo do mouse: atira na direcao do mouse.
public class ArmaJogador : MonoBehaviour
{
    [SerializeField] private float velocidadeTiro = 12f;
    [SerializeField] private float intervalo = 0.25f;   // tempo minimo entre tiros
    [SerializeField] private float tamanhoTiro = 0.25f;
    [SerializeField] private Color corTiro = new Color(1f, 0.9f, 0.2f);

    private float proximoTiro;
    private Vector2 ultimaDirecao = Vector2.down;
    private Rigidbody2D rig;
    private static Sprite spriteTiro;

    void Start()
    {
        rig = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (rig != null && rig.linearVelocity.sqrMagnitude > 0.01f)
            ultimaDirecao = rig.linearVelocity.normalized;

        bool espaco = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool clique = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        if ((!espaco && !clique) || Time.time < proximoTiro) return;
        proximoTiro = Time.time + intervalo;

        Vector2 direcao = ultimaDirecao;
        if (clique && Camera.main != null)
        {
            Vector3 mouse = Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());
            Vector2 d = (Vector2)(mouse - transform.position);
            if (d.sqrMagnitude > 0.0001f) direcao = d.normalized;
        }
        Atirar(direcao);
    }

    void Atirar(Vector2 direcao)
    {
        var tiro = new GameObject("Tiro");
        tiro.transform.position = (Vector2)transform.position + direcao * 0.4f;
        tiro.transform.localScale = Vector3.one * tamanhoTiro;

        var sr = tiro.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteTiro();
        sr.color = corTiro;
        sr.sortingOrder = 10;

        var col = tiro.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.5f;

        var rb = tiro.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.linearVelocity = direcao * velocidadeTiro;

        tiro.AddComponent<ProjetilJogador>();
        Destroy(tiro, 3f);
    }

    static Sprite SpriteTiro()
    {
        if (spriteTiro != null) return spriteTiro;
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                bool dentro = new Vector2(x - 7.5f, y - 7.5f).magnitude <= 7.5f;
                tex.SetPixel(x, y, dentro ? Color.white : new Color(1f, 1f, 1f, 0f));
            }
        tex.Apply();
        spriteTiro = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
        return spriteTiro;
    }
}
