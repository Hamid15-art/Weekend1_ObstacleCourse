
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using StarterAssets;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Health UI")]
    public Image healthFill;
    public TextMeshProUGUI healthText;

    [Header("Game Over UI")]
    public GameObject gameOverPanel;

    private bool gameEnded = false;

    void Start()
    {
        currentHealth = maxHealth;

        gameOverPanel.SetActive(false);

        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        if (gameEnded) return;

        currentHealth -= damage;

        currentHealth = Mathf.Clamp(
            currentHealth, 0, maxHealth
        );

        UpdateHealthUI();

        if (currentHealth == 0)
        {
            GameOver();
        }
    }

    void UpdateHealthUI()
    {
        healthFill.fillAmount =
            (float)currentHealth / maxHealth;

        healthText.text =
            currentHealth + "/" + maxHealth;
    }

    public bool IsAlive
    {
        get { return currentHealth > 0 && !gameEnded; }
    }

    public void CompleteWin()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        GetComponent<StarterAssets.FirstPersonController>().enabled = false;
    }


    void GameOver()
    {
        if (gameEnded) return;

        gameEnded = true;

        gameOverPanel.SetActive(true);

        GetComponent<FirstPersonController>().enabled = false;

        Debug.Log("Game Over!");
    }
}
