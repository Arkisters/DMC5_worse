using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private int Damage = 5;

    [SerializeField] private AttackArea _attackArea;

    private int comboStep = 0;
    private bool canQueueCombo = false;
    private bool isAttacking = false;

    public bool IsAttacking => isAttacking;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void OnAttack(InputValue value)
    {
        if (!value.isPressed) return;

        if (!isAttacking)
        {
            StartCombo();
        }
        else if (canQueueCombo && comboStep < 2 || comboStep < 3)
        {
            comboStep++;
            animator.SetInteger("Combo", comboStep);
            canQueueCombo = false;
            Debug.Log(comboStep);
        }
    }

    private void StartCombo()
    {
        isAttacking = true;
        comboStep = 1;

        animator.SetInteger("Combo", 1);
        animator.SetTrigger("Attack");
    }

    // Called from animation events (via PlayerAnimationEvents)
    public void OpenComboWindow()  => canQueueCombo = true;
    public void CloseComboWindow() => canQueueCombo = false;

    public void DealDamage()
    {
        // Copy the list, since enemies can leave the area while being hit
        foreach (var target in _attackArea._damageablesinRange.ToArray())
        {
            target.Damage(Damage);
        }
    }

    public void FinishCombo()
    {
        isAttacking = false;
        canQueueCombo = false;
        comboStep = 0;

        animator.SetInteger("Combo", 0);
        animator.ResetTrigger("Attack");
    }
}
