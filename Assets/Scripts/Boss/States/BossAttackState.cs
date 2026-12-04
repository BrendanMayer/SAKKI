using UnityEngine;

public class BossAttackState : BossState
{
    public BossAttackState(
        Boss boss,
        BossStateMachine stateMachine,
        string animBoolName)
        : base(boss, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {

        boss.StopMovement();
        boss.FaceTargetAtAttackStart();
        boss.BeginAttack();

        base.Enter();

        boss.CURRENT_STATE = Boss.STATES.ATTACK;
        boss.IsGuarding = false;
    }

    public override void Update()
    {
        base.Update();

        if (boss.AttackAnimationFinished)
        {
            stateMachine.ChangeState(boss.combatState);
            return;
        }
    }

    public override void FixedUpdate()
    {
        boss.StopMovement();
    }

    public override void Exit()
    {
        // Always close damage, including on future interruptions.
        boss.EndAttack();
        boss.StopMovement();

        base.Exit();
    }
}