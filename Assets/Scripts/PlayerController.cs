using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private const string IsWalking = "isWalking";
    private const string IsPunching = "isPunching";
    private const string PunchState = "PlayerPunch";

    [SerializeField] private float speed = 5f;

    private Vector2 movement = Vector2.zero;
    private Rigidbody2D rb;
    private Animator animator;
    private Health health;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError(gameObject.name + ": there is no  Animator");
        }
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError(gameObject.name + ": there is no   Rigidbody2D");
        }
        health = GetComponent<Health>();
        if (health == null)
        {
            Debug.LogError(gameObject.name + ": missing the  Health");
        }
        if (speed <= 0)
        {
            Debug.LogWarning(gameObject.name + ": speed must be positive");
        }
    }

             void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
        {
            return;
        }

        if (GameManager.Instance  != null && GameManager.Instance.IsGameOver())
        {
            movement = Vector2.zero;
            
            
            animator.SetBool(IsWalking, false);
            if (UtilityFunctions.IsAnimationFinished(animator, PunchState))
            {
                animator.SetBool(IsPunching, false);
            }
            return;
            
            
        }
        

        var aValue = Keyboard.current.aKey.value;
        var dValue = Keyboard.current.dKey.value;
        var wValue = Keyboard.current.wKey.value;
        var sValue = Keyboard.current.sKey.value;
        var bLeftClick = Mouse.current.leftButton.wasPressedThisFrame;

        movement = Vector2.zero;
        movement += dValue * Vector2.right;
        movement += wValue * Vector2.up;
        movement += aValue * Vector2.left;
        movement += sValue * Vector2.down;
        movement = movement.normalized;

        animator.SetBool(IsWalking, movement != Vector2.zero);

        if (!UtilityFunctions.IsAnimationFinished(animator, PunchState))
        {
            
            return;
        }
        
        animator.SetBool(IsPunching, false);

            if (bLeftClick)
        {
            animator.SetBool(IsPunching, true);
        }

            
        UtilityFunctions.FaceDirection(transform, movement.x);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + Time.fixedDeltaTime * movement * speed);
    }

    public void OnHit()
    {
        if (health.IsDead() && GameManager.Instance != null)
        {
            GameManager.Instance.LostPlayer();
        }
    }
}