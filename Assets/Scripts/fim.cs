using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class fim : MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 1f;
        GetComponent<Button>().onClick.AddListener(VoltarAoMenu);
    }

    public void VoltarAoMenu()
    {
        SceneManager.LoadScene(0);
    }
}