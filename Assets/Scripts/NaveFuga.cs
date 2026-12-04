using UnityEngine;

public class NaveFuga : MonoBehaviour
{
    [SerializeField] private GameObject[] sprites;

    void Update()
    {
        if (GameManager.instancia == null)
            return;

        int quantidade = GameManager.instancia.orbesColetadas;

        for (int i = 0; i < sprites.Length; i++)
        {
            sprites[i].SetActive(i == quantidade);
        }
    }
}