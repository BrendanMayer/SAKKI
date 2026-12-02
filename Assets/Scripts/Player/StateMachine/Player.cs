using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class Player : Entity
{
    public PlayerStateMachine stateMachine { get; private set; }

    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerParryState parryState { get; private set; }
    public PlayerHitState hitState { get; private set; }
    public PlayerDeathState deathState { get; private set; }
    public PlayerBlockState blockState { get; private set; }
    public PlayerEquipState equipState { get; private set; }



    
    public Animator katanaAnim;
    
    public Camera playerCamera { get; private set; }

    
    

    [Header("Mouse Look Settings")]
    [SerializeField] private float mouseSensitivity = 0.15f;
    [SerializeField] private float mouseSmoothing = 20f;

   
    
    public bool equipStateFinished;
    private float pitch;
    private Vector2 smoothedMouseDelta;

    [Header("Movement Response")]
    public float movementAcceleration = 25f;

    [Header("Boss Contact Push")]
    [Range(1f, 1.5f)]
    public float bossPushMultiplier = 1.05f;

    public enum HitResult
    {
        Damaged,
        Blocked,
        Parried,
        Ignored
    }

    [Header("Defence")]
    [Range(0f, 360f)]
    public float defenceAngle = 120f;

    public float parryActiveDuration = 0.2f;

    private float parryActiveUntil = float.NegativeInfinity;

    private Vector3 bossPushVelocity;
    private float bossPushExpires;

    [Header("Parry Spam Penalty")]
    public float parryResetDelay = 0.6f;
    public float minimumParryWindow = 0.04f;

    [Range(0.1f, 1f)]
    public float repeatedParryMultiplier = 0.5f;

    private int parryAttemptStreak;
    private float lastParryAttemptTime = float.NegativeInfinity;


    public enum STATES
    {
        IDLE,
        MOVE,
        BLOCK,
        PARRY,
        HIT,
        DEATH

    }

    public STATES CURRENT_STATE;

    

    private void Awake()
    {
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        parryState = new PlayerParryState(this, stateMachine, "Parry");
        hitState = new PlayerHitState(this, stateMachine, "Hit");
        deathState = new PlayerDeathState(this, stateMachine, "Death");
        blockState = new PlayerBlockState(this, stateMachine, "Block");
        equipState = new PlayerEquipState(this, stateMachine, "Equip");

    }

    private void Start()
    {
        InitializeComponents();
        playerCamera = Camera.main;
        stateMachine.Initialize(equipState);
        
        

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        QualitySettings.vSyncCount = 1;
    }

    void Update()
    {
        stateMachine.currentState.Update();

        
    }




    public void SetVelocity()
    {
        Vector2 input = PlayerInputManager.instance.ReturnInputVectorNormalized();

        Vector3 forward = playerCamera.transform.forward;
        Vector3 right = playerCamera.transform.right;

        // Keep movement horizontal when looking up or down.
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.y + right * input.x;
        direction = Vector3.ClampMagnitude(direction, 1f);

        Vector3 desiredVelocity = direction * moveSpeed;

        Vector3 horizontalVelocity = new Vector3(
            rb.linearVelocity.x,
            0f,
            rb.linearVelocity.z);

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            desiredVelocity,
            movementAcceleration * Time.fixedDeltaTime);

        if (Time.fixedTime < bossPushExpires &&
        bossPushVelocity.sqrMagnitude > 0.001f)
        {
            Vector3 pushDirection = bossPushVelocity.normalized;
            float pushSpeed = bossPushVelocity.magnitude;

            float currentSpeedAlongPush =
                Vector3.Dot(horizontalVelocity, pushDirection);

            // Keep any sideways movement, but ensure the player
            // moves forward with the boss instead of resisting it.
            if (currentSpeedAlongPush < pushSpeed)
            {
                horizontalVelocity += pushDirection *
                    (pushSpeed - currentSpeedAlongPush);
            }
        }

        rb.linearVelocity = new Vector3(
            horizontalVelocity.x,
            rb.linearVelocity.y,
            horizontalVelocity.z);
    }


    public void HandleMouseLook() {
        Vector2 rawMouseDelta = PlayerInputManager.instance.ReturnMouseInputRaw();

        smoothedMouseDelta = Vector2.Lerp(
            smoothedMouseDelta,
            rawMouseDelta,
            1f - Mathf.Exp(-mouseSmoothing * Time.deltaTime)
        );

        float mouseX = smoothedMouseDelta.x * mouseSensitivity;
        float mouseY = smoothedMouseDelta.y * mouseSensitivity;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -85f, 85f);

        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        float yaw = transform.eulerAngles.y + mouseX;
        SetYawRotation(yaw);
    }

    private void SetYawRotation(float yaw)
    {
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();

  

    private void OnCollisionEnter(Collision collision)
    {
        ReadBossPush(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        ReadBossPush(collision);
    }

    private void ReadBossPush(Collision collision)
    {
        Boss boss = collision.collider.GetComponentInParent<Boss>();

        if (boss == null ||
            boss.stateMachine.currentState != boss.attackState)
            return;

        Vector3 movement = boss.AttackMovementVelocity;
        movement.y = 0f;

        if (movement.sqrMagnitude < 0.01f)
            return;

        Vector3 pushDirection = movement.normalized;

        Vector3 bossForward = boss.transform.forward;
        bossForward.y = 0f;

        // Only forward-moving attacks create this shove.
        if (Vector3.Dot(pushDirection, bossForward.normalized) < 0.5f)
            return;

        Vector3 toPlayer = rb.position - boss.rb.position;
        toPlayer.y = 0f;

        // Don't push someone touching the boss from behind.
        if (Vector3.Dot(toPlayer, pushDirection) <= 0f)
            return;

        bossPushVelocity = movement * bossPushMultiplier;

        // Collision callbacks refresh this while contact continues.
        // Brief grace bridges the next physics update.
        bossPushExpires = Time.fixedTime + Time.fixedDeltaTime * 2f;
    }

    public void BeginParry()
    {
        // Clicking again during an active window cannot extend it.
        if (Time.time < parryActiveUntil)
            return;

        if (Time.time - lastParryAttemptTime >= parryResetDelay)
            parryAttemptStreak = 0;

        float duration = Mathf.Max(
            minimumParryWindow,
            parryActiveDuration *
            Mathf.Pow(repeatedParryMultiplier, parryAttemptStreak));

        parryActiveUntil = Time.time + duration;
        lastParryAttemptTime = Time.time;

        parryAttemptStreak = Mathf.Min(parryAttemptStreak + 1, 10);
    }

    public void EndParry()
    {
        parryActiveUntil = float.NegativeInfinity;
    }

    private bool IsAttackInFront(Vector3 attackerPosition)
    {
        Vector3 direction = attackerPosition - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            return true;

        Vector3 forward = transform.forward;
        forward.y = 0f;

        return Vector3.Angle(forward, direction)
            <= defenceAngle * 0.5f;
    }

    public HitResult ReceiveBossHit(
        int amount,
        Vector3 attackerPosition,
        bool blockable,
        bool parryable)
    {
        if (health <= 0)
            return HitResult.Ignored;

        bool inFront = IsAttackInFront(attackerPosition);

        bool canDeflect =
         stateMachine.currentState == blockState ||
         stateMachine.currentState == parryState;

        bool activeParry =
            canDeflect && Time.time < parryActiveUntil;

        // Check parry first.
        if (inFront && parryable && activeParry)
        {
            EndParry();

            // Reward correct timing: the next attempt gets a full window.
            parryAttemptStreak = 0;

            stateMachine.ChangeState(parryState);
            return HitResult.Parried;
        }

        bool holdingGuard =
            stateMachine.currentState == blockState &&
            PlayerInputManager.instance.IsBlockHeld();

        if (inFront && blockable && holdingGuard)
        {
            animator.SetTrigger("BlockHit");
            katanaAnim.SetTrigger("BlockHit");

            return HitResult.Blocked;
        }

        Damage(amount);
        return HitResult.Damaged;
    }

    public void FinishParry()
    {
        if (stateMachine.currentState != parryState)
            return;

        if (PlayerInputManager.instance.IsBlockHeld())
            stateMachine.ChangeState(blockState);
        else
            stateMachine.ChangeState(idleState);
    }

    public void RestartParryAnimation()
    {
        animator.ResetTrigger("BlockHit");
        katanaAnim.ResetTrigger("BlockHit");

        animator.Play("Base Layer.Parry", 0, 0f);
        katanaAnim.Play("Base Layer.Parry", 0, 0f);
    }
}
