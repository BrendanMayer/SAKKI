using UnityEngine;

public class PlayerMoveState : PlayerState
{
    public PlayerMoveState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.CURRENT_STATE = Player.STATES.MOVE;
    }
    public override void Update()
    {
        base.Update();

        if (PlayerInputManager.instance.ReturnInputVectorNormalized() == Vector2.zero)
        {
            stateMachine.ChangeState(player.idleState);
        }
        
    }

    public override void Exit()
    {
        base.Exit();
    }

}
