using System;
using UnityEngine;

public class PlayerState
{
    protected PlayerStateMachine stateMachine;
    protected Player player;
    protected Rigidbody rb;
    

    private string animBoolName;

    protected float stateTimer;

    public PlayerState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName)
    {
        this.player = _player;
        this.stateMachine = _stateMachine;
        this.animBoolName = _animBoolName;

    }

    public virtual void Enter()
    {
        player.animator.SetBool(animBoolName, true);
        player.katanaAnim.SetBool(animBoolName, true);
        rb = player.rb;
    }

    public virtual void Update()
    {
        //stateTimer -= Time.deltaTime;
        
        player.HandleMouseLook();
        player.SetVelocity();
        Vector2 input = PlayerInputManager.instance.ReturnInputVector();
        float smoothTime = 0.1f;

        player.animator.SetFloat("XMoveInput", input.x, smoothTime, Time.deltaTime);
        player.animator.SetFloat("YMoveInput", input.y, smoothTime, Time.deltaTime);

        player.katanaAnim.SetFloat("XMoveInput", input.x, smoothTime, Time.deltaTime);
        player.katanaAnim.SetFloat("YMoveInput", input.y, smoothTime, Time.deltaTime);


        if (PlayerInputManager.instance.IsBlockJustPressed())
        {
            // Arm the opportunity; don't play Parry yet.
            player.BeginParry();

            // Keep an existing successful-parry reaction playing.
            if (stateMachine.currentState != player.parryState)
                stateMachine.ChangeState(player.blockState);

            return;
        }

        // Holding block cannot interrupt an active parry.
        if (stateMachine.currentState == player.parryState)
            return;

        // Otherwise, block while the button is held.
        if (PlayerInputManager.instance.IsBlockHeld()
            && stateMachine.currentState != player.blockState)
        {
            stateMachine.ChangeState(player.blockState);
        }

        if (!(stateMachine.currentState == player.hitState) && !(stateMachine.currentState == player.parryState)) {
            if (PlayerInputManager.instance.IsAttackPressed())
            {
                stateMachine.ChangeState(player.hitState);
                
                
            }
        }
    }

    public virtual void Exit()
    {
        player.animator.SetBool(animBoolName, false);
        player.katanaAnim.SetBool(animBoolName, false);
    }

    public void SetStateTimer(float duration)
    {
        stateTimer = duration;
    }

    public void ResetStateTimer()
    {
        stateTimer = 0;
    }

    public virtual void AnimationFinishTrigger()
    {
        player.equipStateFinished = true;
    }
}
