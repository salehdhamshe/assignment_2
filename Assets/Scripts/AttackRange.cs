using UnityEngine;

public class AttackRange : MonoBehaviour
{
    private const string PlayerTag = "Player";

    [SerializeField] private Enemy enemy;

    void Awake()
    {
        if (enemy == null)
        {
            Debug.LogError(gameObject.name + ": no Enemy assigned");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemy != null && other.CompareTag(PlayerTag))
        {
            enemy.SetPlayerInRange(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (enemy != null && other.CompareTag(PlayerTag))
        {
            enemy.SetPlayerInRange(false);
        }
    }
}