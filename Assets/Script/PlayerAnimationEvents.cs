using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerAttack playerAttack;
    void Awake()
    {
        playerAttack = GetComponentInParent<PlayerAttack>();
    }

    public void OpenComboWindow()  => playerAttack.OpenComboWindow();
    public void CloseComboWindow() => playerAttack.CloseComboWindow();
    public void FinishCombo() => playerAttack.FinishCombo();
    public void DealDamage() => playerAttack.DealDamage();
}
