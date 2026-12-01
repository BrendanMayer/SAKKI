using System;
using UnityEngine;

public class BossState
{
    protected BossStateMachine stateMachine;
    protected Boss boss;
    protected Rigidbody rb;


    private string animBoolName;

    protected float stateTimer;

    public BossState(Boss _boss, BossStateMachine _stateMachine, string _animBoolName)
    {
        this.boss = _boss;
        this.stateMachine = _stateMachine;
        this.animBoolName = _animBoolName;

    }

    public virtual void Enter()
    {
        boss.animator.SetBool(animBoolName, true);
        
        rb = boss.rb;
    }

    public virtual void Update()
    {
        
    }

    public virtual void FixedUpdate()
    {
    }

    public virtual void Exit()
    {
        boss.animator.SetBool(animBoolName, false);
        
    }

    public void SetStateTimer(float duration)
    {
        stateTimer = duration;
    }

    public void ResetStateTimer()
    {
        stateTimer = 0;
    }

   
}
