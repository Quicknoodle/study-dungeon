using UnityEngine;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public float currentHealth;
    public float maxHealth;
    public TMP_Text healthText;
    public Animator healthTextAnim;
    public GameObject loseScreen;
    private void Start()
    {
        healthText.text = "HP: " + currentHealth + "/" + maxHealth;
    }
    public void ChangeHealth(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        healthTextAnim.Play("TextUpdate");

        healthText.text = "HP: " + currentHealth + "/" + maxHealth;

        if (currentHealth <= 0)
        {
            gameObject.SetActive(false);
            YouLose();
        }
    }

    public void AddMaxHealth(float amount)
    {
        maxHealth += amount;
    }

    public void YouLose()
    {
        loseScreen.SetActive(true);
        foreach (Transform child in loseScreen.transform)
        {
            child.gameObject.SetActive(true); // disables the child
        }
    }
}
