namespace GraKlikanie
{
    public class ArcaneEnemy : Enemy
    {
        private readonly int _magic;

        public ArcaneEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon, int magic, bool isBoss) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackInterval, enemySprite, enemyIcon, isBoss)
        {
            _magic = magic;
        }

        /// <summary>
        /// Modyfikacja Entity.Attack(): obrażenia pochodzą z magii zamiast z siły
        /// i ignorują 100% obrony celu.
        /// </summary>
        /// <param name="target">Istota, która otrzymuje obrażenia.</param>
        public override int Attack(Entity target)
        {
            int damage = Randomize(_magic);
            float armorIgnore = 1.0f;
            return target.ReceiveDamage(damage, armorIgnore);
        }
    }
}
