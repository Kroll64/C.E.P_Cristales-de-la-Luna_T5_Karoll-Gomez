using UnityEngine;
using UnityEngine.SceneManagement;

public class ValidarSeleccion : MonoBehaviour
{
    public SeleccionPersonaje seleccion;

    public void Continuar()
    {
        if (seleccion.kaelSeleccionado)
        {
            SceneManager.LoadScene(1);
        }
        else
        {
            seleccion.textoEstado.text =
                "Selecciona un personaje primero";
        }
    }
}
