using UnityEngine;

public class PlayerBlockState : PlayerState
{
    public PlayerBlockState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }
    public override void Enter()
    {
        base.Enter();
        player.CURRENT_STATE = Player.STATES.BLOCK;
        
    }

    public override void Update()
    {
        base.Update();

        if (stateMachine.currentState != this)
            return;

        if (!PlayerInputManager.instance.IsBlockHeld())
        {
            stateMachine.ChangeState(player.idleState);
        }

    }

    public override void Exit()
    {
        base.Exit();
        
    }
}
