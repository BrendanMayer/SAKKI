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

    [Header("Parry Settings")]
    [SerializeField] private float parryDuration;
    private float parryTimer;
    public bool parryWindow;
    public bool parryFlag;
    public bool equipStateFinished;
    private float pitch;
    private Vector2 smoothedMouseDelta;

    [Header("Movement Response")]
    public float movementAcceleration = 25f;

    [Header("Boss Contact Push")]
    [Range(1f, 1.5f)]
    public float bossPushMultiplier = 1.05f;

    private Vector3 bossPushVelocity;
    private float bossPushExpires;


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
        
        parryTimer = parryDuration;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        QualitySettings.vSyncCount = 1;
    }

    void Update()
    {
        stateMachine.currentState.Update();

        if (parryWindow)
        {
            parryTimer -= Time.deltaTime;
            if (parryTimer <= 0)
            {
                parryWindow = false;
                parryTimer = parryDuration;
            }
        }
        if (PlayerInputManager.instance.IsParryTimerTapped())
        {
            parryWindow = true;
            parryTimer = parryDuration;
            
            parryFlag = true;
        }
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

    public void SetParryWindow(bool _parryWindow)
    {
        parryWindow = _parryWindow;
    }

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
}
