namespace GraKlikanie
{
    public abstract class Enemy : Entity
    {
        private readonly float _dodgeChance;
        private float _cooldown;

        public int GoldPayout { get; protected set; }
        public float AttackInterval { get; set; }
        public string EnemySprite { get; set; }
        public string EnemyIcon { get; set; }
        public bool IsBoss { get; set; }

        public Enemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon, bool isBoss) : base(name, healthPoints, strength, defence)
        {
            _dodgeChance = dodgeChance;
            GoldPayout = goldPayout;
            AttackInterval = attackInterval;
            _cooldown = attackInterval;
            EnemySprite = enemySprite;
            EnemyIcon = enemyIcon;
            IsBoss = isBoss;
        }

        /// <summary>
        /// Odlicza czas do następnego ataku i, gdy cooldown dobiegnie końca, atakuje gracza.
        /// </summary>
        /// <param name="dt">Czas, który upłynął od poprzedniego wywołania (w sekundach).</param>
        /// <param name="player">Atakowany gracz.</param>
        /// <returns>null, jeśli wróg nie atakował; w przeciwnym razie faktycznie zadane obrażenia (0 = gracz się obronił).</returns>
        public int? Tick(float dt, Player player)
        {
            _cooldown -= dt;
            if (_cooldown > 0) return null;

            _cooldown = AttackInterval;
            return Attack(player);
        }

        /// <summary>
        /// Postęp odliczania do następnego ataku: 0 tuż po ataku, 1 tuż przed kolejnym.
        /// </summary>
        public float CooldownProgress => 1f - _cooldown / AttackInterval;

        /// <summary>
        /// Jak <see cref="Entity.ReceiveDamage"/>, ale wróg może uniknąć ciosu.
        /// </summary>
        /// <returns>-1 przy uniku, 0 gdy obrona pochłonęła cały cios, w przeciwnym razie zadane obrażenia.</returns>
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
