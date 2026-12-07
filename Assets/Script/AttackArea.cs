using System.Collections.Generic;
using UnityEngine;
using Interfaces;

public class AttackArea : MonoBehaviour
{
    public List<IDamageable> _damageablesinRange { get; } = new();

    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("ATTACK AREA DETECTED: " + other.name);

        var damageable = other.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            Debug.Log("DAMAGEABLE ENEMY FOUND!");

            if (!_damageablesinRange.Contains(damageable))
                _damageablesinRange.Add(damageable);
        }
    }

    public void OnTriggerExit(Collider other)
    {
        var damagable = other.GetComponentInParent<IDamageable>();
        if (damagable != null && _damageablesinRange.Contains(damagable))
        {
            _damageablesinRange.Remove(damagable);
        }
    }
}
