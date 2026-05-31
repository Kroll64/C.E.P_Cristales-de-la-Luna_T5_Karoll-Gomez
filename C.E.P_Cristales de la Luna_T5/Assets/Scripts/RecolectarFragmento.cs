using UnityEngine;

public class RecolectarFragmento : MonoBehaviour
{
    public static int fragmentos = 0;

    public static int fragmentosNecesarios = 3;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            fragmentos++;

            Debug.Log("Fragmentos: " +
                      fragmentos +
                      "/" +
                      fragmentosNecesarios);

            Destroy(gameObject);
        }
    }
}