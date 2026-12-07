using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    private Animator animator;

    [SerializeField] private float DamageAfterTime;

    [SerializeField] private int Damage;

    [SerializeField] private AttackArea _attackArea;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }
    void OnAttack(InputValue value)
    {
        Debug.Log("ATTACK INPUT RECEIVED");

        if (!value.isPressed) return;

        Debug.Log("STARTING ATTACK");

        animator.SetTrigger("Attack");
        StartCoroutine(Hit(false));
    }

    private IEnumerator Hit(bool strong)
    {
        yield return new WaitForSeconds(strong ? DamageAfterTime : 0f);

        Debug.Log("ATTACK CHECKING FOR ENEMIES");

        Debug.Log("Enemies in range: " + _attackArea._damageablesinRange.Count);

        foreach (var damageable in _attackArea._damageablesinRange)
        {
            Debug.Log("APPLYING DAMAGE");

            damageable.Damage(Damage * (strong ? 3 : 1));
        }
    }
}
