using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.5f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movement;
    private Vector2 mobileMovement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        Vector2 keyboardMovement = new Vector2(
            Input.GetAxisRaw("Horizontal"),
            Input.GetAxisRaw("Vertical")
        );

        movement = keyboardMovement != Vector2.zero
            ? keyboardMovement.normalized
            : mobileMovement.normalized;

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        Vector2 newPosition =
            rb.position + movement * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);
    }

    private void UpdateAnimation()
    {
    bool isMoving = movement.sqrMagnitude > 0.01f;

    animator.SetBool("IsMoving", isMoving);

    if (!isMoving)
    {
        animator.speed = 0f;
        return;
    }

    animator.speed = 0.4f;

    // Use only one animation direction at a time.
    if (Mathf.Abs(movement.x) > Mathf.Abs(movement.y))
    {
        animator.SetFloat("MoveX", movement.x > 0 ? 1f : -1f);
        animator.SetFloat("MoveY", 0f);
    }
    else
    {
        animator.SetFloat("MoveX", 0f);
        animator.SetFloat("MoveY", movement.y > 0 ? 1f : -1f);
    }
    }

    public void SetMobileDirection(Vector2 direction)
    {
        mobileMovement = direction;
    }

    public void StopMobileMovement()
    {
        mobileMovement = Vector2.zero;
    }
}