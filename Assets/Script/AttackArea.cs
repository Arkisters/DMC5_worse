using System.Collections.Generic;
using UnityEngine;
using Interfaces;

public class AttackArea : MonoBehaviour
{
    //a trigger area which keeps track of damageable entities.
    // list IDamageable is every damageable object currently inside the trigger area
    //public getter for playerattack
    public List<IDamageable> _damageablesinRange { get; } = new();

    public void OnTriggerEnter(Collider other) //unity calls this when a collider enters it.
    {
        var damageable = other.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            //avoid adding the same enemy twice if there's multiplecolliders
            if (!_damageablesinRange.Contains(damageable))
                _damageablesinRange.Add(damageable);
        }
    }

    public void OnTriggerExit(Collider other) // unity calls this when a collider leaves it
    {
        var damagable = other.GetComponentInParent<IDamageable>();
        //remove it from the list so enemy stops getting hit if it walked away
        if (damagable != null && _damageablesinRange.Contains(damagable))
        {
            _damageablesinRange.Remove(damagable);
        }
    }
}
