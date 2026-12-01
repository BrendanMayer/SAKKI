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
    }

    public override void Update()
    {
        base.Update();
    }

    public override void Exit()
    {
        base.Exit();
    }

}
