using UnityEngine;

public class VictoriaNivel : MonoBehaviour
{
    public GameObject panelVictoria;

    public void Ganar()
    {
        panelVictoria.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("¡NIVEL COMPLETADO!");
    }
}