using UnityEngine;

public class DanioEnemigo : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        VidaJugador vida =
            collision.gameObject.GetComponent<VidaJugador>();

        if (vida != null)
        {
            float alturaJugador =
                collision.transform.position.y;

            float alturaEnemigo =
                transform.position.y;

            if (alturaJugador > alturaEnemigo + 0.5f)
            {
                Destroy(gameObject);

                Rigidbody2D rb =
                    collision.gameObject.GetComponent<Rigidbody2D>();

                if (rb != null)
                {
                    rb.linearVelocity =
                        new Vector2(rb.linearVelocity.x, 8f);
                }
            }
            else
            {
                vida.RecibirDanio();
            }
        }
    }
}