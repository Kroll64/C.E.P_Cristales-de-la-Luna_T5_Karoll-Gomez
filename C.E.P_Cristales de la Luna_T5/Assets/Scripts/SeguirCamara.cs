using UnityEngine;

public class SeguirCamara : MonoBehaviour
{
    public Transform objetivo;

    public float offsetY = 2f;

    void LateUpdate()
    {
        if (objetivo == null)
            return;

        transform.position = new Vector3(
            objetivo.position.x,
            objetivo.position.y + offsetY,
            -10f
        );
    }
}