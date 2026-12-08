namespace GraKlikanie
{
    public class MeleeWeapon : Weapon
    {
        public float MultiplierAgainstNormal { get; set; }

        public MeleeWeapon(string name, int attack, float multiplierAgainstNormal) : base(name, attack)
        {
            MultiplierAgainstNormal = multiplierAgainstNormal;
        }
    }
}
