using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyBulletHell : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;     // Assign your bullet prefab here
    public float bulletSpeed = 5f;
    public int bulletsPerWave = 12;     // Bullets per circular spread
    public int bulletsPerSpiral = 1;    // Bullets per spiral step

    [Header("Firing Settings")]
    public float startInterval = 2f;
    public float minInterval = 0.8f;
    public float intervalDecreaseRate = 0.01f;

    private float currentInterval;
    public float pauseInterval = 8f;
    private int patternCounter = 0;
    private bool spiralMode = true;
    private float spiralAngle = 0f;

    private float multiplier = 0.2f;
    private int round = 0;
    
    void Start()
    {
        currentInterval = startInterval;
        StartCoroutine(ShootWaves());
    }

    IEnumerator ShootWaves()
    {
        while (true)
        {
            // Wait then shrink interval
            yield return new WaitForSeconds(currentInterval);
            currentInterval = Mathf.Max(minInterval, currentInterval - intervalDecreaseRate) * multiplier;
            if (spiralMode)
            {
                multiplier = 0.2f;
                FireSpiral();
            }
            else
            {
                multiplier = 1.0f;
                FireCircle();
            }

            // count waves
            patternCounter++;
            if (patternCounter >= 5 && spiralMode == false)
            {
                round += 1;
                spiralMode = !spiralMode;
                patternCounter = 0;
            }
            else if (patternCounter >= 20 && spiralMode == true)
            {
                spiralMode = !spiralMode;
                patternCounter = 0;
            }

            if (round == 2) // Make Boss wait and ready to be hit
            {
                round = 0;
                gameObject.GetComponent<SpriteRenderer>().color = Color.maroon;
                yield return new WaitForSeconds(pauseInterval);
                gameObject.GetComponent<SpriteRenderer>().color = Color.white;
            }
                
        }
    }

    void FireCircle()
    {
        float angleStep = 360f / bulletsPerWave;
        float angle = 0f;

        for (int i = 0; i < bulletsPerWave; i++)
        {
            Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;

            ShootBullet(dir);
            angle += angleStep;
        }
    }

    void FireSpiral()
    {
        float angleStep = 20f; // spiral tightness
        
        for (int i = 0; i < bulletsPerSpiral; i++)
        {
            Vector2 dir = new Vector2(Mathf.Cos(spiralAngle * Mathf.Deg2Rad), Mathf.Sin(spiralAngle * Mathf.Deg2Rad)).normalized;

            ShootBullet(dir);
            spiralAngle += angleStep; // rotate angle forward
        }
    }

    void ShootBullet(Vector2 dir)
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        Destroy(bullet, 2f);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = dir * bulletSpeed;
        }
    }
}
