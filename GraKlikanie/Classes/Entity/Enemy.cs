namespace GraKlikanie
{
    public abstract class Enemy : Entity
    {
        protected float _dodgeChance { get; set; }
        protected int _goldPayout { get; set; }
        protected int _attackInterval { get; set; }
        public string EnemySprite { get; set; }
        public string EnemyIcon { get; set; }

        public Enemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, int attackInterval, string enemySprite, string enemyIcon) : base(name, healthPoints, strength, defence)
        {
            _dodgeChance = dodgeChance;
            _goldPayout = goldPayout;
            _attackInterval = attackInterval;
            EnemySprite = enemySprite;
            EnemyIcon = enemyIcon;
        }

        public override int ReceiveDamage(int damage, float armorIgnore = 0)
        {
            if(Random.Shared.NextSingle() < _dodgeChance)
            {
                return -1;
            }

            return base.ReceiveDamage(damage, armorIgnore);
        }

        /// <summary>
        /// Metoda wywoływana przy zejściu życia do 0. Usuwa przeciwnika z pola gry i nagradza gracza sumą złota.
        /// </summary>
        protected override void Die()
        {
            base.Die();
        }
    }
}
