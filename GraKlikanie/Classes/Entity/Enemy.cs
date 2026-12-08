namespace GraKlikanie
{
    public abstract class Enemy : Entity
    {
        protected float _dodgeChance { get; set; }
        protected int _goldPayout { get; set; }
        protected int _attackSpeed { get; set; }
        protected string _enemySprite { get; set; }
        protected string _enemyIcon { get; set; }

        public Enemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, int attackSpeed, string enemySprite, string enemyIcon) : base(name, healthPoints, strength, defence)
        {
            _dodgeChance = dodgeChance;
            _goldPayout = goldPayout;
            _attackSpeed = attackSpeed;
            _enemySprite = enemySprite;
            _enemyIcon = enemyIcon;
        }

        public override void ReciveDamage(int damage, float armorIgnore = 0)
        {
            base.ReciveDamage(damage, armorIgnore);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        public override void Attack(Entity target)
        {
            base.Attack(target);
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
