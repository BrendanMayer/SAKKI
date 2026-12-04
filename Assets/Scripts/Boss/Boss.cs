using Newtonsoft.Json.Bson;
using Unity.IO.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

public class Boss : Entity
{
    public BossStateMachine stateMachine { get; private set; }

    public BossCombatState combatState { get; private set; }
    public BossMoveState moveState { get; private set; }
    public BossTurnState turnState { get; private set; }
    public BossAttackState attackState { get; private set; }


    public enum STATES
    {
        COMBAT,
        MOVE,
        BLOCK,
        TURN,
        ATTACK,
        DEATH

    }

    public STATES CURRENT_STATE;

    
    public Transform target;

    public float meleeRange = 2.5f;

    [Header("Facing")]
    public float combatFacingSpeed = 90f;
    public float turnThreshold = 60f;
    public float combatDecisionDelay = 0.4f;

    [Header("Turn Timing")]
    public float turn90Duration = 0.6f;
    public float turn180Duration = 1f;

    public bool TurnAnimationFinished { get; private set; }

    // Start chasing beyond this distance.
    // meleeRange remains the distance at which the boss stops.
    public float chaseStartRange = 3f;
    public float rotationSpeed = 360f; // Degrees per second.

    [Header("Attack")]
    public float attackCooldown = 1f;

    public bool AttackAnimationFinished { get; private set; }
    public bool AttackDamageActive { get; private set; }

    private float nextAttackTime;

    public bool CanAttack => Time.time >= nextAttackTime;

    public bool IsGuarding { get; set; }
    public bool IsReactingToBlock { get; private set; }

    public Vector3 AttackMovementVelocity { get; private set; }

    [Header("Attack Hit Detection")]
    public float attackHitRange = 3f;

    // Full cone width: 100 means 50 degrees either side.
    [Range(0f, 360f)]
    public float attackHitAngle = 100f;

    public float attackHeightTolerance = 2f;

    private bool hitAppliedThisSwing;

    [Header("Attack Movement")]
    public float attackStopDistance = 1.5f;

    [Header("Combo")]
    [Min(1)]
    public int comboLength = 4;

    public int CurrentComboStep { get; private set; }

    [Header("Attack Selection")]
    public int AttackChoice { get; private set; } = 1;
    

    [Header("Lunge")]
    public float lungeMinRange = 4f;
    public float lungeMaxRange = 7f;
    public float lungeCooldown = 5f;

    private float nextLungeTime;

    [Header("Lunge Distance")]
    // Horizontal travel in the original clip AFTER the takeoff event.
    public float authoredLungeTravel = 4f;

    // Maximum distance this attack is allowed to travel.
    public float maxLungeTravel = 9f;

    private bool lungeDistanceLocked;
    private float lungeMovementScale;
    private float lungeTravelRemaining;

    [Header("Lunge Prediction")]
    // Seconds from LockLungeDistance to CheckAttackHit.
    public float lungeTimeToImpact = 0.35f;

    // Set this to the player's normal maximum movement speed.
    public float predictionSpeedLimit = 5f;

    public float maxPredictionDistance = 2f;
    private float lungeLockTime;
    private float measuredLungeTravel;

    [Header("Attack Defence Rules")]
    public bool currentAttackBlockable = true;
    public bool currentAttackParryable = true;

    private void Awake()
    {
        InitializeComponents();

        stateMachine = new BossStateMachine();
        combatState = new BossCombatState(this, stateMachine, "Combat");
        moveState = new BossMoveState(this, stateMachine, "Move");
        turnState = new BossTurnState(this, stateMachine, "Turn");
        attackState = new BossAttackState(this, stateMachine, "Attack");

    }

    private void Start()
    {
        //SelectAttack(2);
        //stateMachine.Initialize(attackState);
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

    public void BeginTurnAnimation()
    {
        TurnAnimationFinished = false;
    }

    public void FinishTurnAnimation()
    {
        Debug.Log($"Turn event received. Current state: {CURRENT_STATE}");
        if (stateMachine.currentState == turnState)
            TurnAnimationFinished = true;

    }



    public void FaceTargetInCombat()
    {
        if (target == null)
            return;

        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion desiredRotation =
            Quaternion.LookRotation(direction, Vector3.up);

        rb.MoveRotation(Quaternion.RotateTowards(
            rb.rotation,
            desiredRotation,
            combatFacingSpeed * Time.fixedDeltaTime));
    }

    private void OnAnimatorMove()
    {
        if (stateMachine == null)
            return;

        if (stateMachine.currentState == turnState)
        {
            rb.MoveRotation(rb.rotation * animator.deltaRotation);
        }
        else if (stateMachine.currentState == attackState)
        {
            Vector3 movement = animator.deltaPosition;
            movement.y = 0f;

            if (AttackChoice == 2 && lungeDistanceLocked)
            {
                measuredLungeTravel += movement.magnitude;
            }
            movement = AdjustAttackMovement(movement);

            AttackMovementVelocity =
                movement / Time.fixedDeltaTime;

            rb.linearVelocity = new Vector3(
                AttackMovementVelocity.x,
                rb.linearVelocity.y,
                AttackMovementVelocity.z);
        }
    }

    public void BeginAttack()
    {
        AttackAnimationFinished = false;
        AttackDamageActive = false;
        hitAppliedThisSwing = false;
        lungeDistanceLocked = false;
        lungeMovementScale = 1f;
        lungeTravelRemaining = 0f;
        AttackMovementVelocity = Vector3.zero;

        CurrentComboStep = 1;

        animator.SetInteger("AttackChoice", AttackChoice);
        animator.SetInteger("ComboStep", CurrentComboStep);

        if (AttackChoice == 2)
            nextLungeTime = Time.time + lungeCooldown;
    }

    public void AdvanceCombo(int completedStep)
    {
        if (AttackChoice != 1)
            return;

        if (stateMachine.currentState != attackState ||
            AttackAnimationFinished ||
            completedStep != CurrentComboStep ||
            CurrentComboStep >= comboLength)
            return;

        AttackDamageActive = false;

        CurrentComboStep++;
        animator.SetInteger("ComboStep", CurrentComboStep);
    }

    // Animation event: beginning of the damaging swing.
    public void OpenAttackDamage()
    {
        if (stateMachine.currentState != attackState ||
            AttackAnimationFinished)
            return;

        AttackDamageActive = true;
        hitAppliedThisSwing = false;
    }

    // Animation event: end of the damaging swing.
    public void CloseAttackDamage()
    {
        if (stateMachine.currentState != attackState)
            return;

        AttackDamageActive = false;
    }

    // Animation event: after the attack's recovery finishes.
    public void FinishAttackAnimation(int completedStep)
    {
        if (AttackChoice != 1)
            return;

        if (stateMachine.currentState != attackState ||
            completedStep != CurrentComboStep ||
            CurrentComboStep != comboLength)
            return;

        AttackDamageActive = false;
        AttackAnimationFinished = true;
    }

    public void EndAttack()
    {
        AttackDamageActive = false;

        // Pause between attacks, starting when this action ends.
        nextAttackTime = Time.time + attackCooldown;
        AttackMovementVelocity = Vector3.zero;
    }

    // Animation event at the swing's impact moment.
    public void CheckAttackHit()
    {
        if (AttackChoice == 2 && target != null)
        {
            Vector3 toffset = target.position - rb.position;
            toffset.y = 0f;

            float angle = toffset.sqrMagnitude > 0.001f
                ? Vector3.Angle(transform.forward, toffset)
                : 0f;

            Debug.Log(
                $"Lunge impact: " +
                $"locked={lungeDistanceLocked}, " +
                $"elapsed={Time.time - lungeLockTime:F3}s, " +
                $"distance={toffset.magnitude:F2}, " +
                $"range={attackHitRange:F2}, " +
                $"angle={angle:F1}, " +
                $"allowedAngle={attackHitAngle * 0.5f:F1}, " +
                $"travelRemaining={lungeTravelRemaining:F2}, " +
                $"damageActive={AttackDamageActive}");
        }

        if (AttackChoice == 2)
        {
            Debug.Log(
                $"Original lunge travel before impact: " +
                $"{measuredLungeTravel:F3} metres");
        }

        if (stateMachine.currentState != attackState ||
            !AttackDamageActive ||
            AttackAnimationFinished ||
            hitAppliedThisSwing ||
            target == null)
            return;

        Vector3 offset = target.position - transform.position;

        // Avoid hitting targets on a different floor.
        if (Mathf.Abs(offset.y) > attackHeightTolerance)
            return;

        Vector3 flatOffset = offset;
        flatOffset.y = 0f;

        if (flatOffset.sqrMagnitude >
            attackHitRange * attackHitRange)
            return;

        Vector3 flatForward = transform.forward;
        flatForward.y = 0f;

        // At essentially the same horizontal position,
        // treat the target as inside the cone.
        if (flatOffset.sqrMagnitude > 0.0001f)
        {
            float angle = Vector3.Angle(flatForward, flatOffset);

            if (angle > attackHitAngle * 0.5f)
                return;
        }

        Player hitPlayer = target.GetComponentInParent<Player>();

        if (hitPlayer != null)
        {
            // Consume this swing even if it is blocked or parried.
            hitAppliedThisSwing = true;

            Player.HitResult result = hitPlayer.ReceiveBossHit(
                damage,
                transform.position,
                currentAttackBlockable,
                currentAttackParryable);

            // Boss reactions/posture can use this result later.
            return;
        }

        IDamageable damageable =
            target.GetComponentInParent<IDamageable>();

        if (damageable == null)
            return;

        hitAppliedThisSwing = true;
        damageable.Damage(damage);
    }

    public void FaceTargetAtAttackStart()
    {
        if (target == null)
            return;

        Vector3 direction = target.position - rb.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        // Immediate alignment before the first attack plays.
        rb.rotation = Quaternion.LookRotation(direction, Vector3.up);
    }

    public void BeginUnblockableAttack() {
        currentAttackParryable = false;
        currentAttackBlockable = false;
        SakkiVision.instance.EnableVision();
    }

    public void FinishUnblockableAttack() {
        currentAttackParryable = true;
        currentAttackBlockable = true;
        SakkiVision.instance.DisableVision();
    }

    public bool CanLunge(float distance)
    {
        return CanAttack &&
               Time.time >= nextLungeTime &&
               distance >= lungeMinRange &&
               distance <= lungeMaxRange;
    }

    public void SelectAttack(int choice)
    {
        AttackChoice = choice;
    }

    public void FinishLungeAnimation()
    {
        if (stateMachine.currentState != attackState ||
            AttackChoice != 2)
            return;

        AttackDamageActive = false;
        AttackAnimationFinished = true;
    }

    public void LockLungeDistance()
    {
        if (stateMachine.currentState != attackState ||
            AttackChoice != 2 ||
            lungeDistanceLocked ||
            target == null)
            return;

        Vector3 playerVelocity = Vector3.zero;

        Rigidbody targetBody =
            target.GetComponentInParent<Rigidbody>();

        if (targetBody != null)
        {
            playerVelocity = targetBody.linearVelocity;
            playerVelocity.y = 0f;

            playerVelocity = Vector3.ClampMagnitude(
                playerVelocity, predictionSpeedLimit);
        }

        Vector3 prediction = Vector3.ClampMagnitude(
            playerVelocity * lungeTimeToImpact,
            maxPredictionDistance);

        Vector3 predictedPosition = target.position + prediction;

        Vector3 toDestination = predictedPosition - rb.position;
        toDestination.y = 0f;

        float distance = toDestination.magnitude;

        // Aim once toward the predicted impact position.
        if (distance > 0.001f)
        {
            rb.rotation = Quaternion.LookRotation(
                toDestination / distance,
                Vector3.up);
        }

        float requiredTravel = Mathf.Clamp(
            distance - attackStopDistance,
            0f,
            maxLungeTravel);

        lungeMovementScale =
            requiredTravel / Mathf.Max(0.01f, authoredLungeTravel);

        lungeTravelRemaining = requiredTravel;
        lungeDistanceLocked = true;

        // Keep these while using your diagnostic logs.
        lungeLockTime = Time.time;
        measuredLungeTravel = 0f;
    }

    private Vector3 AdjustAttackMovement(Vector3 movement)
    {
        if (AttackChoice == 2 && lungeDistanceLocked)
        {
            movement *= lungeMovementScale;

            movement = Vector3.ClampMagnitude(
                movement, lungeTravelRemaining);

            lungeTravelRemaining = Mathf.Max(
                0f,
                lungeTravelRemaining - movement.magnitude);

            return movement;
        }

        // Normal combos and the lunge's preparation.
        if (target == null)
            return Vector3.zero;

        Vector3 toPlayer = target.position - rb.position;
        toPlayer.y = 0f;

        float availableMovement =
            Mathf.Max(0f, toPlayer.magnitude - attackStopDistance);

        return Vector3.ClampMagnitude(movement, availableMovement);
    }
}
