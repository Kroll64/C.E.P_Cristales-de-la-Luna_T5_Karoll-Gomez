using UnityEngine;

public class VidaJugador : MonoBehaviour
{
    public int vidas = 3;

    private HUDVidas hud;

    void Start()
    {
        hud = FindFirstObjectByType<HUDVidas>();

        hud.ActualizarVidas(vidas);
    }

    public void RecibirDanio()
    {
        vidas--;

        Debug.Log("Vidas restantes: " + vidas);

        hud.ActualizarVidas(vidas);

        if (vidas <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        Debug.Log("GAME OVER");

        GameManager gm =
            FindFirstObjectByType<GameManager>();

        gm.MostrarGameOver();

        gameObject.SetActive(false);
    }
}