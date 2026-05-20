using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Collider2D hitEnemy = Physics2D.OverlapCircle(
                attackPoint.position,
                attackRange,
                enemyLayers
            );

            if(hitEnemy != null)
            {
                Destroy(hitEnemy.gameObject);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if(attackPoint == null)
            return;

        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
