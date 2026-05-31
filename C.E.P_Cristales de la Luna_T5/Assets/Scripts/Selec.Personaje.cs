using TMPro;
using UnityEngine;

public class SeleccionPersonaje : MonoBehaviour
{
    public TextMeshProUGUI textoEstado;

    public bool kaelSeleccionado = false;

    public void SeleccionarKael()
    {
        kaelSeleccionado = true;

        textoEstado.text = "Kael seleccionado";
    }

    public void PersonajeBloqueado()
    {
        kaelSeleccionado = false;

        textoEstado.text = "Personaje bloqueado";
    }
}