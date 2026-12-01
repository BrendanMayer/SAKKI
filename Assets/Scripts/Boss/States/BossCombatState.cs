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

        if (boss.DistanceToTarget() > boss.chaseStartRange)
        {
            stateMachine.ChangeState(boss.moveState);
            return;
        }
    }

    public override void FixedUpdate()
    {
        boss.StopMovement();
    }

    public override void Exit()
    {
        boss.IsGuarding = false;
        base.Exit();
    }
}