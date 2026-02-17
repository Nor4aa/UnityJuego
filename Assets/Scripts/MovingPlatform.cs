using UnityEngine;
public class MovingPlatform : MonoBehaviour
{
    public Transform posA, posB;
    public float speed = 3f;

    // Guardamos las posiciones iniciales para que no se muevan con la plataforma
    private Vector3 posAWorld;
    private Vector3 posBWorld;
    private Vector3 targetPos;

    void Start()
    {
        if (posA != null && posB != null)
        {
            posAWorld = posA.position;
            posBWorld = posB.position;
            targetPos = posBWorld;
        }
    }

    void Update()
    {
        if (posA == null || posB == null) return;

        // Cambiar de objetivo cuando estemos cerca de uno de los extremos
        if (Vector2.Distance(transform.position, posAWorld) <= 0.1f)
            targetPos = posBWorld;
        else if (Vector2.Distance(transform.position, posBWorld) <= 0.1f)
            targetPos = posAWorld;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
    }
    
    // Esto hace que el jugador se mueva con la plataforma
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(this.transform);
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            collision.transform.SetParent(null);
    }
}
