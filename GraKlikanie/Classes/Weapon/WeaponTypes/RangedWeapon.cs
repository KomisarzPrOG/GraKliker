namespace GraKlikanie
{
    public class RangedWeapon : Weapon
    {
        public RangedWeapon(string name, int attack, float multiplier, string sprite) : base(name, attack, multiplier, sprite) { }

        public override int GetDamageAgainstEnemy(Enemy target)
        {
            if (target is RangedEnemy) return (int)(Attack * Multiplier);
            else return Attack;
        }
    }
}
