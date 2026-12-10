using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private const string PlayerTag = "Player";
    private const string IsWalking = "isWalking";
     private const string IsPunching = "isPunching";
    private const string IsHurting = "isHurting";
    private const string IsDying = "isDying";
     private const string PunchState = "EnemyPunch";
     private const string HurtState = "EnemyHurt";
     private const string DieState = "EnemyDie";

    [SerializeField] private float speed = 2f;
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float blinkDuration = 1f;
    [SerializeField] private int blinkCount = 5;

    private Rigidbody2D rb;
    private Animator animator;
    private Health health;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private Vector2 movement = Vector2.zero;
     private Coroutine attackCoroutine;
     private bool isDead = false;
    private bool isHurt = false;
    private bool playerInRange = false;

    void Awake()
    {
        
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            
            Debug.LogError(gameObject.name + ": missing Rigidbody2D");
            
        }
        
        animator  = GetComponent<Animator>();
        if (animator == null)
            
        {
            Debug.LogError(gameObject.name + ": missing Animator");
        }
        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.LogError(gameObject.name + ": missing Health");
        }
        
        
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError(gameObject.name + ": missing SpriteRenderer");
        }
        if (speed <= 0 || attackCooldown < 0 || blinkDuration <= 0 || blinkCount <= 0)
        {
            Debug.LogWarning(gameObject.name + ": Enemy values must be positive");
        }
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
        if (playerObject == null)
        {
            Debug.LogError(gameObject.name + ": no object with the  tag Player");
            return;
        }
        player  =  playerObject.transform;
    }

    void Update()
    {
        if (isDead || isHurt)
        {
            movement = Vector2.zero;
            animator.SetBool(IsWalking, false);
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver())
        {
            StopAttack();
            movement = Vector2.zero;
            animator.SetBool(IsWalking, false);
            return;
        }

        if (player == null)
        {
            return;
        }

        Vector2 direction = ((Vector2)player.position - rb.position).normalized;

        if (playerInRange)
        {
            movement = Vector2.zero;
            StartAttack();
        }
        else
        {
            StopAttack();
            movement = direction;
        }

        animator.SetBool(IsWalking, movement != Vector2.zero);
        UtilityFunctions.FaceDirection(transform, direction.x);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Time.fixedDeltaTime * movement * speed);
    }

    public void SetPlayerInRange(bool inRangee)
    {
        playerInRange = inRangee;
    }

    private void StartAttack()
    {
        if (attackCoroutine == null)
        {
            attackCoroutine = StartCoroutine(AttackLoop());
        }
    }

    private void StopAttack()
    {
        if (attackCoroutine != null)
        {
            StopCoroutine(attackCoroutine);
            attackCoroutine = null;
            animator.SetBool(IsPunching, false);
        }
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            animator.SetBool(IsPunching, true);
            yield return WaitTheAnimation(PunchState);

            animator.SetBool(IsPunching, false);
            yield return new WaitForSeconds(attackCooldown);
        }
    }

    private IEnumerator WaitTheAnimation(string stateName)
    {
        yield return null;
        while (!UtilityFunctions.IsAnimationFinished(animator, stateName))
        {
            yield return null;
        }
    }

    public void OnHit()
    {
        if (isDead)
        {
            return;
        }

        StopAttack();

        if (health.IsDead())
        {
            Die();
        }
        else
        {
            StartCoroutine(TakeHurtt());
        }
    }

    private IEnumerator TakeHurtt()
    {
        isHurt = true;
        animator.SetBool(IsHurting, true);
        yield return WaitTheAnimation(HurtState);

        animator.SetBool(IsHurting, false);
        isHurt = false;
    }

    private void Die()
    {
        isDead = true;
        movement = Vector2.zero;
        animator.SetBool(IsDying, true);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.PlayerWon();
        }

        StartCoroutine(DeathRoutine());
    }

    private IEnumerator DeathRoutine()
    {
        yield return WaitTheAnimation(DieState);

        float interval = blinkDuration / (blinkCount * 2);
        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(interval);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(interval);
        }

        Destroy(gameObject);
    }
}