using UnityEngine;

public class Entity : MonoBehaviour, IDamageable
{
    public Rigidbody rb { get; private set; }
    public Animator animator { get; private set; }

    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Combat Settings")]
    public int health;
    public int damage;

    protected void InitializeComponents()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        InitializeComponents();
    }

    public void SetVelocity()
    {
        Vector3 moveDirection = CalculateMoveDirection();
        moveDirection *= moveSpeed;
        rb.linearVelocity = new Vector3(moveDirection.x, rb.linearVelocity.y, moveDirection.z);
    }

    public Vector3 CalculateMoveDirection()
    {
        Vector2 inputVector = PlayerInputManager.instance.ReturnInputVectorNormalized();
        Vector3 moveDirection = new Vector3(inputVector.x, 0, inputVector.y);
        return -moveDirection;
    }

    public void Damage(int _damage)
    {
        health -= _damage;
    }
}
