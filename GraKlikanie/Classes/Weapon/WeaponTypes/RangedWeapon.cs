namespace GraKlikanie
{
    public class RangedWeapon : Weapon
    {
        public RangedWeapon(string name, int attack, float multiplier, string sprite, float pierce = 0.3f) : base(name, attack, multiplier, sprite)
        {
            Pierce = Math.Clamp(pierce, 0f, 1f);
        }

        public override int GetDamageAgainstEnemy(Enemy target)
        {
            if (target is RangedEnemy) return (int)(Attack * Multiplier);
            else return Attack;
        }
    }
}
