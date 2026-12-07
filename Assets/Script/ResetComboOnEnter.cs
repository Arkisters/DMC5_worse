using UnityEngine;

public class ResetComboOnEnter : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var attack = animator.GetComponentInParent<PlayerAttack>();
        if (attack != null)
            attack.FinishCombo();
    }
}
