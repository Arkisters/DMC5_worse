using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    //simply forwards animation events
    private PlayerAttack playerAttack;
    void Awake()
    {
        playerAttack = GetComponentInParent<PlayerAttack>();
    }
    //animation events that are forwarded to playerattack
    public void OpenComboWindow()  => playerAttack.OpenComboWindow();
    public void CloseComboWindow() => playerAttack.CloseComboWindow();
    public void FinishCombo() => playerAttack.FinishCombo();
    public void DealDamage() => playerAttack.DealDamage();
}
