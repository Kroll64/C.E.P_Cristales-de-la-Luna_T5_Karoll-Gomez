using UnityEngine;
using TMPro;

public class HUDContador : MonoBehaviour
{
    public TMP_Text textoFragmentos;
    public TMP_Text textoCuchillos;

    public MovimientoJugador jugador;

    void Start()
    {
        RecolectarFragmento.fragmentos = 0;
    }

    void Update()
    {
        textoFragmentos.text =
            RecolectarFragmento.fragmentos +
            "/" +
            RecolectarFragmento.fragmentosNecesarios;

        textoCuchillos.text =
            jugador.cuchillos.ToString();
    }
}