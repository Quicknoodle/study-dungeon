using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public int damage = 1;     // Damage to apply
    public float lifetime = 5f; // Destroy bullet after time

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.ChangeHealth(-damage);
            }
            Destroy(gameObject);
        }
    }
}
