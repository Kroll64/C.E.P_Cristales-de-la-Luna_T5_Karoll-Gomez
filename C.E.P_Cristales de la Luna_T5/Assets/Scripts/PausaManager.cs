using UnityEngine;
using UnityEngine.SceneManagement;

public class PausaManager : MonoBehaviour
{
    public GameObject panelPausa;

    public void Pausar()
    {
        panelPausa.SetActive(true);

        Time.timeScale = 0f;
    }

    public void Continuar()
    {
        panelPausa.SetActive(false);

        Time.timeScale = 1f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VolverMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }
}