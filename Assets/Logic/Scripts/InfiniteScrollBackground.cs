using UnityEngine;

public class InfiniteScrollBackground : MonoBehaviour
{
    public float speed = 2f;          // velocidad de scroll
    public float imageWidth = 20f;    // ancho de la imagen (ajústalo en el Inspector)

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Mover hacia la izquierda
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // Si la imagen se desplazó más que su ancho, reiniciamos
        if (transform.position.x <= startPos.x - imageWidth)
        {
            transform.position = startPos;
        }
    }
}