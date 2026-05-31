using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject panelGameOver;
    public GameObject panelWin;
    public GameObject panelPausa;

    public void MostrarGameOver()
    {
        panelGameOver.SetActive(true);
    }

    public void MostrarVictoria()
    {
        panelWin.SetActive(true);
    }

    public void MostrarPausa()
    {
        panelPausa.SetActive(true);
    }

    public void OcultarPausa()
    {
        panelPausa.SetActive(false);
    }
}