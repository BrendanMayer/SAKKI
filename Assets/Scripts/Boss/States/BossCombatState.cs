using UnityEngine;

public class BossCombatState : BossState
{
    public BossCombatState(
        Boss boss,
        BossStateMachine stateMachine,
        string animBoolName)
        : base(boss, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        boss.CURRENT_STATE = Boss.STATES.COMBAT;
        boss.IsGuarding = true;
        boss.StopMovement();

        stateTimer = boss.combatDecisionDelay;
    }

    public override void Update()
    {
        base.Update();

        if (boss.target == null || boss.IsReactingToBlock)
            return;

        // Wait after entering Combat before choosing another action.
        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f)
            return;

        // Only request another turn once the delay has finished.
        if (Mathf.Abs(boss.AngleToTarget()) > boss.turnThreshold)
        {
            stateMachine.ChangeState(boss.turnState);
            return;
        }

        if (boss.DistanceToTarget() > boss.chaseStartRange)
        {
            stateMachine.ChangeState(boss.moveState);
            return;
        }
    }

    public override void FixedUpdate()
    {
        boss.StopMovement();

        //if (boss.target == null || boss.IsReactingToBlock)
        //    return;

        //// Leave large rotations to TurnState.
        //if (Mathf.Abs(boss.AngleToTarget()) <= boss.turnThreshold)
        //    boss.FaceTargetInCombat();
    }

    public override void Exit()
    {
        boss.IsGuarding = false;
        base.Exit();
    }
}