using UnityEngine;

public class PlayerParryState : PlayerState
{
    public PlayerParryState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.parryFlag = false;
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
