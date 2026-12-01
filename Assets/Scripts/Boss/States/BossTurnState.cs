using UnityEngine;

public class BossTurnState : BossState
{
    private Quaternion startRotation;
    
    public BossTurnState(
        Boss boss,
        BossStateMachine stateMachine,
        string animBoolName)
        : base(boss, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        float targetAngle =
            boss.target != null ? boss.AngleToTarget() : 0f;

        int turnAmount =
            Mathf.Abs(targetAngle) >= 135f ? 180 : 90;

        int signedTurnAngle =
            targetAngle < 0f ? -turnAmount : turnAmount;

        // Select the clip BEFORE base.Enter() enables Turn.
        boss.animator.SetInteger("TurnAngle", signedTurnAngle);

        boss.BeginTurnAnimation();

        base.Enter();

        boss.CURRENT_STATE = Boss.STATES.TURN;
        boss.IsGuarding = false;
        boss.StopMovement();
    }

    public override void Update()
    {
        base.Update();

        if (boss.TurnAnimationFinished)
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
        boss.StopMovement();
        Debug.Log("Turn exited");
        base.Exit();
    }
}