using UnityEngine;

public class Hitbox : MonoBehaviour
{
    [SerializeField] private int damage = 0;
    [SerializeField] private string targetTag = "";

    void Awake()
    {
        if (damage <= 0)
        {
            Debug.LogWarning(gameObject.name + ": damage must be positive");
        }
        if (targetTag == "")
        {
            Debug.LogWarning(gameObject.name + ": targetTag is empty");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag))
        {
            return;
        }

        Health targetHealth = other.GetComponent<Health>();
        if (targetHealth == null)
        {
            Debug.LogWarning(other.name + " has no Health");
            return;
        }

        targetHealth.TakeDamage(damage);

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.OnHit();
        }

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.OnHit();
        }
    }
}