using UnityEngine;

public class BossCombatState : BossState
{
    public BossCombatState(Boss _boss, BossStateMachine _stateMachine, string _animBoolName) : base(_boss, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        boss.CURRENT_STATE = Boss.STATES.COMBAT;

        
        boss.IsGuarding = true;
        stateTimer = boss.combatDecisionDelay;
    }

    public override void Update()
    {
        base.Update();

        if (boss.target == null)
            return;

        // Stay in Combat until the block reaction finishes.
        if (boss.IsReactingToBlock)
            return;

        stateTimer -= Time.deltaTime;

        float angle = boss.AngleToTarget();

        if (Mathf.Abs(angle) > boss.turnThreshold)
        {
            //stateMachine.ChangeState(boss.turnState);
            return;
        }

        

        if (boss.DistanceToTarget() > boss.meleeRange)
        {
            stateMachine.ChangeState(boss.moveState);
            return;
        }

        // Nothing available yet: remain guarded and retry later.
        stateTimer = 0.2f;
    }

    public override void Exit()
    {

        boss.IsGuarding = false;
       
        base.Exit();
    }

}
