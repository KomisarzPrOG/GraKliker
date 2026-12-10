namespace GraKlikanie
{
    public class ArcaneEnemy : Enemy
    {
        int _magic { get; set; }

        public ArcaneEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, int attackInterval, string enemySprite, string enemyIcon, int magic) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackInterval, enemySprite, enemyIcon)
        {
            _magic = magic;
        }

        /// <summary>
        /// Modyfikacja podstawowej metody Entity.Attack().
        /// Damage zamiast Strength przyjmuje _magic.
        /// Ignorowane jest 100% defensywy przeciwnika.
        /// </summary>
        /// <param name="target">Instacja klasy Entity</param>
        public override int Attack(Entity target)
        {
            int damage = _magic;
            float armorIgnore = 1.0f;
            target.ReciveDamage(damage, armorIgnore);
            return damage;
        }
    }
}
