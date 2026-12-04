using UnityEngine;

public class BossMoveState : BossState
{
    public BossMoveState(
        Boss boss,
        BossStateMachine stateMachine,
        string animBoolName)
        : base(boss, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        boss.CURRENT_STATE = Boss.STATES.MOVE;
        boss.IsGuarding = false;
    }

    public override void Update()
    {
        base.Update();

        if (boss.target == null)
        {
            stateMachine.ChangeState(boss.combatState);
            return;
        }

        if (boss.CanLunge(boss.DistanceToTarget()))
        {
            stateMachine.ChangeState(boss.combatState);
            return;
        }

        if (boss.DistanceToTarget() <= boss.meleeRange + 0.05f)
        {
            stateMachine.ChangeState(boss.combatState);
            return;
        }
    }

    public override void FixedUpdate()
    {
        boss.MoveTowardsTarget();
    }

    public override void Exit()
    {
        boss.StopMovement();
        base.Exit();
    }
}