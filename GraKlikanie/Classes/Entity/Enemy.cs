namespace GraKlikanie
{
    public abstract class Enemy : Entity
    {
        protected float _dodgeChance { get; set; }
        public int GoldPayout { get; protected set; }
        public float AttackInterval { get; set; }
        private float _cooldown { get; set; }
        public string EnemySprite { get; set; }
        public string EnemyIcon { get; set; }

        public Enemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon) : base(name, healthPoints, strength, defence)
        {
            _dodgeChance = dodgeChance;
            GoldPayout = goldPayout;
            AttackInterval = attackInterval;
            _cooldown = attackInterval;
            EnemySprite = enemySprite;
            EnemyIcon = enemyIcon;
        }

        public int? Tick(float dt, Player player)
        {
            _cooldown -= dt;
            if (_cooldown > 0) return null;

            _cooldown = AttackInterval;
            return Attack(player);
        }
        public float CooldownProgress => 1f - _cooldown / AttackInterval;

        public override int ReceiveDamage(int damage, float armorIgnore = 0)
        {
            if(Random.Shared.NextSingle() < _dodgeChance)
            {
                return -1;
            }

            return base.ReceiveDamage(damage, armorIgnore);
        }
    }
}
