using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;

public class Boss : Entity
{
    public BossStateMachine stateMachine { get; private set; }

    public BossCombatState combatState { get; private set; }
    public BossMoveState moveState { get; private set; }


    public enum STATES
    {
        COMBAT,
        MOVE,
        BLOCK,
        PARRY,
        HIT,
        DEATH

    }

    public STATES CURRENT_STATE;

    
    public Transform target;

    public float meleeRange = 2.5f;
    public float turnThreshold = 65f;
    public float combatDecisionDelay = 0.4f;

    // Start chasing beyond this distance.
    // meleeRange remains the distance at which the boss stops.
    public float chaseStartRange = 3f;
    public float rotationSpeed = 360f; // Degrees per second.

    public bool IsGuarding { get; set; }
    public bool IsReactingToBlock { get; private set; }

    private void Awake()
    {
        InitializeComponents();

        stateMachine = new BossStateMachine();
        combatState = new BossCombatState(this, stateMachine, "Combat");
        moveState = new BossMoveState(this, stateMachine, "Move");
    }

    private void Start()
    {
        stateMachine.Initialize(combatState);
    }

    private void Update()
    {
        stateMachine.currentState.Update();
    }

    private void FixedUpdate()
    {
        stateMachine.currentState?.FixedUpdate();
    }



    public void StopMovement()
    {
        Vector3 velocity = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0f, velocity.y, 0f);
    }

    public void MoveTowardsTarget()
    {
        if (target == null)
        {
            StopMovement();
            return;
        }

        Vector3 offset = target.position - rb.position;
        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance <= meleeRange)
        {
            StopMovement();
            return;
        }

        Vector3 direction = offset / distance;

        // Avoid moving past our stopping distance in one physics step.
        float speed = Mathf.Min(
            moveSpeed,
            (distance - meleeRange) / Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed);

        Quaternion targetRotation =
            Quaternion.LookRotation(direction, Vector3.up);

        rb.MoveRotation(Quaternion.RotateTowards(
            rb.rotation,
            targetRotation,
            rotationSpeed * Time.fixedDeltaTime));
    }

    public float DistanceToTarget()
    {
        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        return offset.magnitude;
    }

    public float AngleToTarget()
    {
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return 0f;

        return Vector3.SignedAngle(
            transform.forward, direction, Vector3.up);
    }
}
