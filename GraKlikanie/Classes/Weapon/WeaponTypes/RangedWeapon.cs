namespace GraKlikanie
{
    public class RangedWeapon : Weapon
    {
        public float MultiplierAgainstFlying { get; set; }

        public RangedWeapon(string name, int attack, float multiplierAgainstFlying) : base(name, attack)
        {
            MultiplierAgainstFlying = multiplierAgainstFlying;
        }
    }
}
