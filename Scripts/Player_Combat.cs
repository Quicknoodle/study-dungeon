using UnityEngine;

public class Player_Combat : MonoBehaviour
{
    public Transform attackPoint;
    public float weaponRange = 1;
    public float knockbackForce = 5;
    public float stunTime = .3f;
    public LayerMask enemyLayer;
    public float damage = 1;
    public Animator anim;

    public float cooldown = 1;
    private float timer;

    public void AddDamage(float add)
    {
        damage += add;
    }

    public void AddKnockback(float add)
    {
        knockbackForce += add;
        
    }

    public void LowerCooldown(float subtract)
    {
        cooldown -= subtract * 0.1f;
        if (cooldown < 0)
        {
            cooldown = 0;
        }
    }

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }
    public void Attack()
    {
        if (timer <= 0)
        {
            anim.SetBool("isAttacking", true);

            timer = cooldown;
        }
    }

    public void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackPoint.position, weaponRange, enemyLayer);
        foreach (Collider2D enemy in enemies)
        {
            if (enemy.isTrigger) continue;
            if (enemies.Length > 0)
            {
                enemy.GetComponent<Enemy_Health>().ChangeHealth(-damage);
                enemy.GetComponent<Enemy_Knockback>().Knockback(transform, knockbackForce, stunTime);
            }
        }
    }
    public void FinishAttacking()
    {
        anim.SetBool("isAttacking", false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, weaponRange);
    }
}
