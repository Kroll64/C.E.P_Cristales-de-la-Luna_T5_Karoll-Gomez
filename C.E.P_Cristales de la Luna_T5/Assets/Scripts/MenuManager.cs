using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject panelMenu;
    public GameObject panelOpciones;
    public GameObject panelSeleccionPersonaje;

    public void MostrarOpciones()
    {
        panelMenu.SetActive(false);
        panelOpciones.SetActive(true);
    }

    public void MostrarSeleccionPersonaje()
    {
        panelMenu.SetActive(false);
        panelSeleccionPersonaje.SetActive(true);
    }

    public void VolverMenu()
    {
        panelOpciones.SetActive(false);
        panelSeleccionPersonaje.SetActive(false);

        panelMenu.SetActive(true);
    }
}