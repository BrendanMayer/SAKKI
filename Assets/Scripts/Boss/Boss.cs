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

    public bool IsGuarding { get; set; }
    public bool IsReactingToBlock { get; private set; }

    private void Awake()
    {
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
