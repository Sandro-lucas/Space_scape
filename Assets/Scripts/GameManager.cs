using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia { private set; get; }
    public int orbesColetadas;
    private int fase_atual = 0;
    private bool trocandoFase = false;

    [SerializeField] private Text titulo;
    [SerializeField] private GameObject menuOpcoes;
    [SerializeField] private List<Fase> fases;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (menuOpcoes != null) menuOpcoes.SetActive(false);
    }

    public void ColetarOrbe()
    {
        if (orbesColetadas < 5) orbesColetadas++;
        Debug.Log("Baterias: " + orbesColetadas + "/5");
    }

    public void ColetarBateria()
    {
        ColetarOrbe();
    }

    public void TrocarDeFase()
    {
        if (trocandoFase) return;
        if (orbesColetadas < 5)
        {
            Debug.Log("Ainda faltam " + (5 - orbesColetadas) + " baterias.");
            return;
        }

        if (fases == null || fase_atual + 1 >= fases.Count)
        {
            Vitoria();
            return;
        }

        string proxima = fases[fase_atual + 1].nome;
        if (!Application.CanStreamedLevelBeLoaded(proxima))
        {
            Vitoria();
            return;
        }

        trocandoFase = true;
        fase_atual++;
        orbesColetadas = 0;
        SceneManager.LoadScene(proxima);
        trocandoFase = false;
    }

    public void Derrota()
    {
        if (trocandoFase) return;
        trocandoFase = true;
        orbesColetadas = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        trocandoFase = false;
    }

    public void Vitoria()
    {
        Debug.Log("Neil conseguiu escapar!");
    }

    public void Demonstracao()
    {
        if (titulo != null) titulo.text = "SPACE ESCAPE";
    }

    public void IniciarJogo()
    {
        orbesColetadas = 0;
        fase_atual = 1;
        if (menuOpcoes != null) menuOpcoes.SetActive(false);
        SceneManager.LoadScene("Fase1");
    }

    public void MenuOpcoes()
    {
        if (menuOpcoes != null) menuOpcoes.SetActive(!menuOpcoes.activeSelf);
    }

    public void SairDoJogo()
    {
        Application.Quit();
    }
}
