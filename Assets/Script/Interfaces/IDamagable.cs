namespace Interfaces
{
    //anything that takes damage implements this.
    //attack and shoot scripts only know about this interface, so never need to care what object they are hitting
    public interface IDamageable
    {
        //called by the attacke with the amount of damage to apply
        public void Damage(int damageAmount);
    }
}