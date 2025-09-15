using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public float currentHealth;
    public float maxHealth;
    public QuizManagerTMP questionManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    public void ChangeHealth(float amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        else if (currentHealth <= 0)
        {
            if (gameObject.name == "Job")
            {
                questionManager.triggerWinScreen();
            }
            Destroy(gameObject);
        }
    }
}
