namespace GraKlikanie
{
    public class MagicWeapon : Weapon
    {
        public float MultiplierAgainstArcane { get; set; }

        public MagicWeapon(string name, int attack, float multiplierAgainstArcane) : base(name, attack)
        {
            MultiplierAgainstArcane = multiplierAgainstArcane;
        }
    }
}
