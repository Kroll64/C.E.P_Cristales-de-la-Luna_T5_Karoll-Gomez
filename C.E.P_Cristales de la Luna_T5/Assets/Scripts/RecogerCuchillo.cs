using UnityEngine;

public class RecogerCuchillo : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        MovimientoJugador jugador =
            other.GetComponent<MovimientoJugador>();

        if (jugador != null)
        {
            jugador.RecogerCuchillo();

            Destroy(gameObject);
        }
    }
}