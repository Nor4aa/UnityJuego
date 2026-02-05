using UnityEngine;

public class Enemy : MonoBehaviour
{
    
    [Header("Damage to Player")]
    public int damage = 1;

    [Header("Health")]
    public int maxHealth = 1;   // número de golpes que aguanta
    private int currentHealth;

    private Transform playerTransform;


    private void Awake()
    {
        currentHealth = maxHealth;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            playerTransform = p.transform;

    }

    public virtual void TakeHit(int damage)
{
    currentHealth -= damage;

    if (currentHealth > 0)
    {
        FacePlayer();
    }
    else
    {
        Die();
    }
}

protected virtual void Die()
{
    Destroy(gameObject);
}



    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Enemy OnCollisionEnter2D con Player");

            // Quitar vida
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                Debug.Log("Enemy llama a TakeDamage(" + damage + ")");
                gm.TakeDamage(damage);
            }
            else
            {
                Debug.LogError("Enemy no encuentra GameManager en la escena");
            }

            // Animación de daño en el jugador
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.Hurt();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Enemy OnTriggerEnter2D con Player");

            // Quitar vida
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                Debug.Log("Enemy (trigger) llama a TakeDamage(" + damage + ")");
                gm.TakeDamage(damage);
            }
            else
            {
                Debug.LogError("Enemy (trigger) no encuentra GameManager en la escena");
            }

            // Animación de daño en el jugador
            Player player = other.GetComponent<Player>();
            if (player != null)
            {
                player.Hurt();
            }
        }
    }

  protected void FacePlayer()
{
    if (playerTransform == null) return;

    float direction = playerTransform.position.x - transform.position.x;

    if (direction > 0)
        transform.eulerAngles = new Vector3(0f, 0f, 0f);
    else
        transform.eulerAngles = new Vector3(0f, 180f, 0f);
}


}
