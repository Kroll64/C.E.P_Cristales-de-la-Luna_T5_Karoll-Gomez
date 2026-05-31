using UnityEngine;
using UnityEngine.UI;

public class HUDVidas : MonoBehaviour
{
    public GameObject corazon1;
    public GameObject corazon2;
    public GameObject corazon3;

    public void ActualizarVidas(int vidas)
    {
        corazon1.SetActive(vidas >= 1);
        corazon2.SetActive(vidas >= 2);
        corazon3.SetActive(vidas >= 3);
    }
}