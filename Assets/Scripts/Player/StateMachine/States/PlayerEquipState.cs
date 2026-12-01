using UnityEngine;

public class PlayerEquipState : PlayerState
{
    public PlayerEquipState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        
    }
    public override void Update()
    {
        base.Update();
        if (player.equipStateFinished)
        {
            player.stateMachine.ChangeState(player.idleState);
            
        }
    }

    public override void Exit()
    {
        base.Exit();
        player.katanaAnim.SetBool("Equip", false);
    }

}
