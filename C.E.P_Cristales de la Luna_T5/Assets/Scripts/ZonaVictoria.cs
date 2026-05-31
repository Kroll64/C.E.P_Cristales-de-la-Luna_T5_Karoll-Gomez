using UnityEngine;

public class ZonaVictoria : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (RecolectarFragmento.fragmentos >=
            RecolectarFragmento.fragmentosNecesarios)
        {
            VictoriaNivel victoria =
                FindFirstObjectByType<VictoriaNivel>();

            if (victoria != null)
            {
                victoria.Ganar();
            }
        }
        else
        {
            Debug.Log("Te faltan fragmentos.");
        }
    }
}