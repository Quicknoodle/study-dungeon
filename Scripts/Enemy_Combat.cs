using UnityEngine;

public class Orc_Combat : MonoBehaviour
{
    public int basicdamage = 1;
    public Transform attackPoint;
    public float weaponRange;
    public float knockbackForce;
    public float stunTime;
    public LayerMask playerLayer;

    public void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, playerLayer);
        if (hits.Length > 0)
        {
            hits[0].GetComponent<PlayerHealth>().ChangeHealth(-basicdamage);
            hits[0].GetComponent<Movement>().Knockback(transform, knockbackForce, stunTime);
        }
    }
}
