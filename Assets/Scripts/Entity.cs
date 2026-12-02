using UnityEngine;

public class Entity : MonoBehaviour, IDamageable
{
    public Rigidbody rb { get; private set; }
    public Animator animator { get; private set; }

    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Combat Settings")]
    public int health = 100;
    public int damage = 20;

    protected void InitializeComponents()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        InitializeComponents();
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
        Player player;
        Boss boss;
        if (player = GetComponent<Player>()) {
            UIManager.instance.health.DamagePoints(_damage);
        }
        else if (boss = GetComponent<Boss>())
        {
            UIManager.instance.bossHealth.DamagePoints(_damage);
        }
    }
}
