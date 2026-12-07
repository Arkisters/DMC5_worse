using System.Collections.Generic;
using UnityEngine;
using Interfaces;

public class AttackArea : MonoBehaviour
{
    public List<IDamageable> _damageablesinRange { get; } = new();

    public void OnTriggerEnter(Collider other)
    {
        var damageable = other.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {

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
