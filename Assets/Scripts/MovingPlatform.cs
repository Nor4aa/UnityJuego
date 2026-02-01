using UnityEngine;
public class MovingPlatform : MonoBehaviour
{
    public Transform posA, posB;
    public float speed = 3f;
    Vector3 targetPos;
    void Start()
    {
        if (posA != null && posB != null)
        {
            targetPos = posB.position;
        }
    }
    void Update()
    {
        if (posA == null || posB == null) return;

        if (Vector2.Distance(transform.position, posA.position) < 0.1f) targetPos = posB.position;
        if (Vector2.Distance(transform.position, posB.position) < 0.1f) targetPos = posA.position;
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