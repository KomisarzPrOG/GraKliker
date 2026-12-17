namespace GraKlikanie
{
    public class MeleeEnemy : Enemy
    {
        public MeleeEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, float attackInterval, string enemySprite, string enemyIcon, bool isBoss) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackInterval, enemySprite, enemyIcon, isBoss) { }
            
    }
}
