namespace GraKlikanie
{
    public class MeleeWeapon : Weapon
    {
        public MeleeWeapon(string name, int attack, float multiplier, string sprite) : base(name, attack, multiplier, sprite) { }

        public override int GetDamageAgainstEnemy(Enemy target)
        {
            if (target is MeleeEnemy) return (int)(Attack * Multiplier);
            else return Attack;
        }
    }
}
