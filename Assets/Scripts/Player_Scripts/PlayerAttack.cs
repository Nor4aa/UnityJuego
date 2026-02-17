using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Ataque")]
    public Transform attackPoint;        // Un hijo del Player, delante del personaje
    public float attackRadius = 0.6f;    // Radio del ataque
    public LayerMask enemyLayers;        // Capa(s) donde están los enemigos
    public int damage = 1;               // Daño por golpe

    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        // Clic derecho del ratón (botón 1) → atacar
        if (Input.GetMouseButtonDown(1))
        {
            Attack();
        }
    }

    private void Attack()
    {
        // Disparar animación (si tienes triggers de ataque)
        if (anim != null)
        {
            anim.SetTrigger("Attack");
        }

        // Detectar todos los enemigos en el radio del ataque
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, enemyLayers);

        foreach (Collider2D hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeHit(damage);   // Método del Enemy que resta vida
            }
        }
    }

    // Solo para ver el área de ataque en la Scene
    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
