using Interfaces;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private TargetLockSystem targetLockSystem;//provides locked enemy and aim point
    [SerializeField] private int damage = 2;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private float range = 30f; //max shootingn range
    [SerializeField] private Transform muzzle; //empty object at the muzzle
    [SerializeField] private LayerMask hitMask; // what bullets hit
    [SerializeField] private StyleRank styleRank; //keep track of style

    private StarterAssetsInputs input;
    private PlayerAttack playerAttack;
    private Animator animator;
    private InputAction shootAction;
    private float nextFireTime;

    private bool IsLocked => input.isTargetLocked && targetLockSystem.Enemy != null; //only count if locked is held and there is an enemy

    private void Awake()
    {
        input = GetComponent<StarterAssetsInputs>();
        playerAttack = GetComponent<PlayerAttack>();
        animator = GetComponentInChildren<Animator>();

        shootAction = GetComponent<PlayerInput>().actions["Shoot"];
    }

    private void Update()
    {
        //only shoot while butten is held, locked on, not swinging sword and past the fire rate delay
        if (!shootAction.IsPressed() || !IsLocked || playerAttack.IsAttacking) return;
        if (Time.time < nextFireTime) return;

        Fire();
    }

    private void Fire()
    {
        nextFireTime = Time.time + fireRate;
        animator.SetTrigger("Shoot"); //plays shoot animation for upper body.

        Vector3 dir = (targetLockSystem.AimPoint - muzzle.position).normalized; //direction from the gun barrel to the enemy's chest
        Debug.DrawRay(muzzle.position, dir * range, Color.red, 0.5f); //red line to check shots

        if (Physics.Raycast(muzzle.position, dir, out RaycastHit hit, range, hitMask,
                QueryTriggerInteraction.Ignore)) //ignore trigger colliders (sword attack area)
        {
            var damageable = hit.collider.GetComponentInParent<IDamageable>();
            if (damageable != null)
            {
                damageable.Damage(damage);
                if (styleRank != null) styleRank.AddDamage(damage);
            }
            
        }
    }
}