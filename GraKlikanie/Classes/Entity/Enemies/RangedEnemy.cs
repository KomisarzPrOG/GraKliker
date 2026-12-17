namespace GraKlikanie
{
    public class RangedEnemy : Enemy
    {
        private readonly float _pierce;

        public RangedEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon, float pierce, bool isBoss) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackInterval, enemySprite, enemyIcon, isBoss)
        {
            _pierce = pierce;
        }

        /// <summary>
        /// Modyfikacja Entity.Attack(): atak ignoruje część obrony celu (ułamek 0–1 podany w konstruktorze).
        /// </summary>
        /// <param name="target">Istota, która otrzymuje obrażenia.</param>
        public override int Attack(Entity target)
        {
            int damage = Randomize(Strength);
            float armorIgnore = _pierce;
            return target.ReceiveDamage(damage, armorIgnore);
        }
    }
}
