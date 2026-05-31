using UnityEngine;

public class CuchilloLanzado : MonoBehaviour
{
    public float velocidad = 10f;

    private float direccion = 1f;

    public void Configurar(float dir)
    {
        direccion = dir;

        Destroy(gameObject, 3f);
    }

    private void Update()
    {
        transform.Translate(
            Vector2.right *
            direccion *
            velocidad *
            Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<DanioEnemigo>() != null)
        {
            Destroy(other.gameObject);

            Destroy(gameObject);
        }
    }
}
