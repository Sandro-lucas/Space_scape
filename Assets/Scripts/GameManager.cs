using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { get; private set; }
    public int orbesColetadas;
    [SerializeField] private Text titulo;
    [SerializeField] private GameObject menuOpcoes;
    [SerializeField] private AudioSource musica;
    private Text painel;
    private bool trocandoFase;
    private bool venceu;
    private string aviso = "";
    private float fimAviso;
    private const int meta = 5;
    public bool EstaCarregandoBateria { get; private set; }

    void Awake()
    {
        instancia = this;
        SceneManager.sceneLoaded += AoCarregar;
        if (musica != null) musica.volume = PlayerPrefs.GetFloat("volumeMusica", 0.35f);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= AoCarregar;
        if (instancia == this) instancia = null;
    }

    void AoCarregar(Scene cena, LoadSceneMode modo)
    {
        trocandoFase = false;
        EstaCarregandoBateria = false;
        GameObject objeto = GameObject.Find("Contador de baterias");
        painel = objeto == null ? null : objeto.GetComponent<Text>();
        GameObject opcoes = GameObject.Find("MenuOpções");
        if (opcoes != null) menuOpcoes = opcoes;
        if (menuOpcoes != null) menuOpcoes.SetActive(false);
        AtualizarPainel();
    }

    void Update()
    {
        if (fimAviso > 0 && Time.time >= fimAviso)
        {
            fimAviso = 0;
            aviso = "";
            AtualizarPainel();
        }
    }

    void AtualizarPainel()
    {
        if (painel != null)
            painel.text = "FASE " + SceneManager.GetActiveScene().buildIndex + "   |   ENTREGUES " + orbesColetadas + "/" + meta + "   |   CARREGANDO " + (EstaCarregandoBateria ? "1/1" : "0/1") + "\n" + aviso;
    }

    public void ColetarOrbe()
    {
        orbesColetadas = Mathf.Min(meta, orbesColetadas + 1);
        AtualizarPainel();
    }

    public void ColetarBateria()
    {
        ColetarOrbe();
    }

    public void ColetarBateria(GameObject bateria)
    {
        if (EstaCarregandoBateria || bateria == null || !bateria.activeSelf) return;
        EstaCarregandoBateria = true;
        bateria.SetActive(false);
        aviso = "Leve a bateria ate a saida!";
        fimAviso = Time.time + 2f;
        AtualizarPainel();
    }

    public bool EntregarBateria()
    {
        if (!EstaCarregandoBateria) return false;
        EstaCarregandoBateria = false;
        ColetarOrbe();
        return true;
    }

    public void TrocarDeFase()
    {
        if (trocandoFase) return;
        EntregarBateria();
        if (orbesColetadas < meta)
        {
            aviso = "Ainda faltam " + (meta - orbesColetadas) + " baterias!";
            fimAviso = Time.time + 3f;
            AtualizarPainel();
            return;
        }
        int proxima = SceneManager.GetActiveScene().buildIndex + 1;
        if (proxima >= SceneManager.sceneCountInBuildSettings)
        {
            Vitoria();
            return;
        }
        Carregar(proxima);
    }

    void Carregar(int fase)
    {
        trocandoFase = true;
        orbesColetadas = 0;
        EstaCarregandoBateria = false;
        aviso = "";
        fimAviso = 0;
        Time.timeScale = 1f;
        SceneManager.LoadScene(fase);
    }

    public void Derrota()
    {
        if (!trocandoFase && !venceu) Carregar(SceneManager.GetActiveScene().buildIndex);
    }

    public void Vitoria()
    {
        venceu = true;
        aviso = "VOCE ESCAPOU! Pressione Enter para voltar ao menu.";
        AtualizarPainel();
        Time.timeScale = 0f;
    }

    void LateUpdate()
    {
        var teclado = UnityEngine.InputSystem.Keyboard.current;
        if (teclado == null) return;
        if ((venceu && teclado.enterKey.wasPressedThisFrame) ||
            (SceneManager.GetActiveScene().buildIndex > 0 && teclado.escapeKey.wasPressedThisFrame))
        {
            venceu = false;
            Carregar(0);
        }
    }

    public void IniciarJogo()
    {
        venceu = false;
        Carregar(1);
    }

    public void Demonstracao()
    {
        if (titulo != null) titulo.text = "PONTO CEGO";
    }

    public void MenuOpcoes()
    {
        if (menuOpcoes == null)
        {
            foreach (Transform item in FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (item.name == "MenuOpções") { menuOpcoes = item.gameObject; break; }
        }
        if (menuOpcoes != null)
        {
            menuOpcoes.SetActive(!menuOpcoes.activeSelf);
            if (menuOpcoes.activeSelf)
            {
                Slider volume = menuOpcoes.GetComponentInChildren<Slider>();
                if (volume != null) volume.SetValueWithoutNotify(PlayerPrefs.GetFloat("volumeMusica", 0.35f));
            }
        }
    }

    public void VolumeMusica(float valor)
    {
        if (musica != null) musica.volume = valor;
        PlayerPrefs.SetFloat("volumeMusica", valor);
    }

public void SairDoJogo()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
