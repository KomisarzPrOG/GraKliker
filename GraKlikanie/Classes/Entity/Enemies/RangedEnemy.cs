namespace GraKlikanie
{
    public class RangedEnemy : Enemy
    {
        float _pierce { get; set; }

        public RangedEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, int attackSpeed, string enemySprite, string enemyIcon, int pierce) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackSpeed, enemySprite, enemyIcon)
        {
            _pierce = pierce;
        }

        /// <summary>
        /// Modyfikacja podstawowej metody Entity.Attack().
        /// Damage zamiast Strength przyjmuje _magic.
        /// Ignorowane jest 100% defensywy przeciwnika.
        /// </summary>
        /// <param name="target">Instacja klasy Entity</param>
        public override void Attack(Entity target)
        {
            int damage = Strength;
            float armorIgnore = _pierce;
            target.ReciveDamage(damage, armorIgnore);
        }
    }
}
