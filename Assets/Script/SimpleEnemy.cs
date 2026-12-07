using Interfaces;
using UnityEngine;

public class SimpleEnemy : MonoBehaviour, IDamageable
{
    public void Damage(int damageAmount) //calls whenever player hurts the enemy
    {
        Debug.Log($"Ouch -{damageAmount}");
    }
}
