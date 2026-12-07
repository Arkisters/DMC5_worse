using Interfaces;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private TargetLockSystem targetLockSystem;
    [SerializeField] private int damage = 2;
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private float range = 30f;
    [SerializeField] private Transform muzzle;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private LayerMask hitMask; // exclude the Player layer

    private StarterAssetsInputs input;
    private PlayerAttack playerAttack;
    private Animator animator;
    private InputAction shootAction;
    private float nextFireTime;

    private bool IsLocked => input.isTargetLocked && targetLockSystem.Enemy != null;

    private void Awake()
    {
        input = GetComponent<StarterAssetsInputs>();
        playerAttack = GetComponent<PlayerAttack>();
        animator = GetComponentInChildren<Animator>();

        shootAction = GetComponent<PlayerInput>().actions["Shoot"];
    }

    private void Update()
    {
        if (!shootAction.IsPressed() || !IsLocked || playerAttack.IsAttacking) return;
        if (Time.time < nextFireTime) return;

        Fire();
    }

    private void Fire()
    {
        nextFireTime = Time.time + fireRate;
        animator.SetTrigger("Shoot");

        if (muzzleFlash != null) muzzleFlash.Play();

        Vector3 dir = (targetLockSystem.AimPoint - muzzle.position).normalized;
        Debug.DrawRay(muzzle.position, dir * range, Color.red, 0.5f);

        if (Physics.Raycast(muzzle.position, dir, out RaycastHit hit, range, hitMask,
                QueryTriggerInteraction.Ignore))
        {
            var damageable = hit.collider.GetComponentInParent<IDamageable>();
            damageable?.Damage(damage);
        }
    }
}