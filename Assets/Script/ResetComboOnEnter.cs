using UnityEngine;

public class ResetComboOnEnter : StateMachineBehaviour
{
    //helps to make sure that when player is back to normal animation combo is reset.
    //unity calls this the momenet the animator enters the state this script is attached to (idle, walk and run)
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var attack = animator.GetComponentInParent<PlayerAttack>();
        if (attack != null)
            attack.FinishCombo();
    }
}
