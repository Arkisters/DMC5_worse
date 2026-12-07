using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private int Damage = 5;

    [SerializeField] private AttackArea _attackArea; //trigger area in front of player

    [SerializeField] private StyleRank styleRank; //keep track of style

    private int comboStep = 0; //keeps track of which combo we're on
    private bool canQueueCombo = false; //keeps track of if it's possible to do the next attack in combo
    private bool isAttacking = false; //is true while the combo is underway. is false when combo reset

    public bool IsAttacking => isAttacking; //read-only access for playershoot, so can't shoot while sword attacking

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void OnAttack(InputValue value) //called automatically by playerinput when "attack" action is used
    {
        if (!value.isPressed) return; //ignore button release

        if (!isAttacking) //begin combo if not attacking
        {
            StartCombo();
        }
        else if (canQueueCombo && comboStep < 2 || comboStep < 3) // pressed again during the combo window, so queue next attack
        {
            comboStep++;
            animator.SetInteger("Combo", comboStep); //set combo interger for the animation to play, 2nd attack = combo 2 and 3rd attack = combo 3
            canQueueCombo = false; //prevents multiple attacks to be queued from one window
        }
    }

    private void StartCombo()
    {
        isAttacking = true;
        comboStep = 1;
        // combo = 1 and attack trigger moves animator to 1st sword attack
        animator.SetInteger("Combo", 1);
        animator.SetTrigger("Attack");
    }

    // Called from animation events (via PlayerAnimationEvents)
    public void OpenComboWindow()  => canQueueCombo = true; //animation event: player can attack again to chain attacks
    public void CloseComboWindow() => canQueueCombo = false; //animation event: player can no longger attack to chain attacks

    public void DealDamage()
    {
        // Copy the list, since enemies can leave the area while being hit
        foreach (var target in _attackArea._damageablesinRange.ToArray())
        {
            target.Damage(Damage);
            if (styleRank != null) styleRank.AddDamage(Damage);
        }
    }

    public void FinishCombo() // resets everything. called by ResetComboOnEnter whenanimator returns to normal
    {
        isAttacking = false;
        canQueueCombo = false;
        comboStep = 0;

        animator.SetInteger("Combo", 0);
        animator.ResetTrigger("Attack"); //clear any leftover trigger so it doesn't fire again.
    }
}
