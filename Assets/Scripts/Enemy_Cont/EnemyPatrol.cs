using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;

    private Vector3 target;

    private void Start()
    {
        if (pointA != null && pointB != null)
        {
            target = pointB.position;
        }
    }

    private void Update()
{
    if (pointA == null || pointB == null) return;

    // Movernos hacia el objetivo actual
    transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

    // Si estamos muy cerca del objetivo, cambiar al otro
    if (Vector3.Distance(transform.position, target) <= 0.5f)
    {
        if (target == pointB.position)
            target = pointA.position;
        else
            target = pointB.position;

        // Opcional: voltear sprite al cambiar de dirección
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }
}
}
