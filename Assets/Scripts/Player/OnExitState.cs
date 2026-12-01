using UnityEngine;

public class OnExitState : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Player player = animator.GetComponentInParent<Player>();
        player.stateMachine.ChangeState(player.idleState);
    }
}
