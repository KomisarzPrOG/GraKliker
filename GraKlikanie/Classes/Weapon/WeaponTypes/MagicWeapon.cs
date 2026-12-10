namespace GraKlikanie
{
    public class MagicWeapon : Weapon
    {
        public MagicWeapon(string name, int attack, float multiplier, string sprite) : base(name, attack, multiplier, sprite) { }

        public override int GetDamageAgainstEnemy(Enemy target)
        {
            if (target is ArcaneEnemy) return (int)(Attack * Multiplier);
            else return Attack;
        }
    }
}
