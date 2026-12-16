namespace GraKlikanie
{
    public class ArcaneEnemy : Enemy
    {
        int _magic { get; set; }

        public ArcaneEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon, int magic) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackInterval, enemySprite, enemyIcon)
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
            int damage = Randomize(_magic);
            float armorIgnore = 1.0f;
            return target.ReceiveDamage(damage, armorIgnore);
        }
    }
}
