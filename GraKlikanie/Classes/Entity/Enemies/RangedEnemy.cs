namespace GraKlikanie
{
    public class RangedEnemy : Enemy
    {
        float _pierce { get; set; }

        public RangedEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon, float pierce) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackInterval, enemySprite, enemyIcon)
        {
            _pierce = pierce;
        }

        /// <summary>
        /// Modyfikacja podstawowej metody Entity.Attack().
        /// Ignorowane jest _pierce defensywy przeciwnika.
        /// </summary>
        /// <param name="target">Instacja klasy Entity</param>
        public override int Attack(Entity target)
        {
            int damage = Randomize(Strength);
            float armorIgnore = _pierce;
            return target.ReceiveDamage(damage, armorIgnore);
        }
    }
}
