using UnityEngine;
using System.Collections;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    public float fuerzaSalto = 8f;

    public float velocidadDash = 12f;
    public float duracionDash = 0.2f;

    public float velocidadDeslizamiento = 8f;
    public float duracionDeslizamiento = 0.5f;

    public int cuchillos = 0;

    public GameObject cuchilloPrefab;
    public Transform puntoDisparo;

    private Rigidbody2D rb;

    private bool enSuelo = true;
    private int saltosRestantes = 2;

    private bool haciendoDash = false;
    private bool deslizando = false;

    private float direccionMirada = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (haciendoDash || deslizando)
            return;

        float movimiento = 0;

        if (Input.GetKey(KeyCode.A))
        {
            movimiento = -1;
        }

        if (Input.GetKey(KeyCode.D))
        {
            movimiento = 1;
        }

        rb.linearVelocity = new Vector2(
            movimiento * velocidad,
            rb.linearVelocity.y
        );

        if (movimiento > 0)
        {
            direccionMirada = 1;

            transform.localScale = new Vector3(
                Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }

        if (movimiento < 0)
        {
            direccionMirada = -1;

            transform.localScale = new Vector3(
                -Mathf.Abs(transform.localScale.x),
                transform.localScale.y,
                transform.localScale.z
            );
        }

        if ((Input.GetKeyDown(KeyCode.Space) ||
             Input.GetKeyDown(KeyCode.W))
             && saltosRestantes > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                fuerzaSalto
            );

            saltosRestantes--;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            StartCoroutine(Dash());
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            StartCoroutine(Deslizamiento());
        }

        if (Input.GetMouseButtonDown(1))
        {
            LanzarCuchillo();
        }
    }

    public void RecogerCuchillo()
    {
        cuchillos++;

        Debug.Log("Cuchillos: " + cuchillos);
    }

    public void LanzarCuchillo()
    {
        if (cuchillos <= 0)
            return;

        cuchillos--;

        Debug.Log("Cuchillos restantes: " + cuchillos);

        GameObject nuevoCuchillo =
            Instantiate(
                cuchilloPrefab,
                puntoDisparo.position,
                Quaternion.identity
            );

        CuchilloLanzado cuchillo =
            nuevoCuchillo.GetComponent<CuchilloLanzado>();

        cuchillo.Configurar(direccionMirada);
    }

    IEnumerator Dash()
    {
        haciendoDash = true;

        rb.linearVelocity = new Vector2(
            direccionMirada * velocidadDash,
            0
        );

        yield return new WaitForSeconds(duracionDash);

        haciendoDash = false;
    }

    IEnumerator Deslizamiento()
    {
        deslizando = true;

        if (direccionMirada > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 90);
        }

        rb.linearVelocity = new Vector2(
            direccionMirada * velocidadDeslizamiento,
            0
        );

        yield return new WaitForSeconds(duracionDeslizamiento);

        transform.rotation = Quaternion.Euler(0, 0, 0);

        deslizando = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        enSuelo = true;
        saltosRestantes = 2;
    }
}