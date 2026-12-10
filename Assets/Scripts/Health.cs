using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    private int HealthNow;

    void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning(gameObject.name + ": maxHealth must be positive");
        }
        HealthNow = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            Debug.LogWarning(gameObject.name + ": damage cant be negative");
            
            return; }
        if (IsDead())
        {
            return;
        }

        HealthNow -= damage;

        if (HealthNow < 0)
        {
            HealthNow = 0;
        }

        Debug.Log(gameObject.name + " health: " + HealthNow);
    }

    public bool IsDead()
    {
        return HealthNow == 0;
    }
}