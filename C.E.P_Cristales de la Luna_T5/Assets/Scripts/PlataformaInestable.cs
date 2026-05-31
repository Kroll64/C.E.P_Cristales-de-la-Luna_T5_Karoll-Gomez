using System.Collections;
using UnityEngine;

public class PlataformaInestable : MonoBehaviour
{
    public float tiempoAntesDeCaer = 2f;

    public float tiempoReaparicion = 2f;

    private SpriteRenderer spriteRenderer;

    private BoxCollider2D boxCollider;

    private bool activada = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")
            && !activada)
        {
            StartCoroutine(CicloPlataforma());
        }
    }

    IEnumerator CicloPlataforma()
    {
        activada = true;

        yield return new WaitForSeconds(
            tiempoAntesDeCaer
        );

        spriteRenderer.enabled = false;

        boxCollider.enabled = false;

        yield return new WaitForSeconds(
            tiempoReaparicion
        );

        spriteRenderer.enabled = true;

        boxCollider.enabled = true;

        activada = false;
    }
}
