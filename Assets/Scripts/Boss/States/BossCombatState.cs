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

        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f)
            return;

        if (Mathf.Abs(boss.AngleToTarget()) > boss.turnThreshold)
        {
            stateMachine.ChangeState(boss.turnState);
            return;
        }

        float distance = boss.DistanceToTarget();

        if (boss.CanLunge(distance))
        {
            boss.SelectAttack(2);
            stateMachine.ChangeState(boss.attackState);
            return;
        }

        if (distance > boss.meleeRange + 0.1f)
        {
            stateMachine.ChangeState(boss.moveState);
            return;
        }

        if (boss.CanAttack)
        {
            boss.SelectAttack(1);
            stateMachine.ChangeState(boss.attackState);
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