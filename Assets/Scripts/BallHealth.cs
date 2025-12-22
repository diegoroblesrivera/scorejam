using UnityEngine;
using UnityEngine.UI;

public class BallHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Liquid")]
    public RectTransform liquid;
    public float maxLiquidHeight = 120f;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateLiquid();
    }

    public void Gain(float amount = 5f)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        UpdateLiquid();
    }

    public void Lose(float amount = 10f)
    {
        currentHealth -= amount;
        UpdateLiquid();

        if (currentHealth <= 0)
            Die();
    }

    void UpdateLiquid()
    {
        float t = currentHealth / maxHealth;
        liquid.sizeDelta = new Vector2(
            liquid.sizeDelta.x,
            maxLiquidHeight * t
        );
    }

    void Die()
    {
        Debug.Log("GAME OVER");
        Time.timeScale = 0f;
    }
}
