namespace GraKlikanie
{
    public class MeleeEnemy : Enemy
    {
        public MeleeEnemy(string name, int healthPoints, int strength, int defence, float dodgeChance, int goldPayout, int attackSpeed, string enemySprite, string enemyIcon) : base(name, healthPoints, strength, defence, dodgeChance, goldPayout, attackSpeed, enemySprite, enemyIcon) { }
            
    }
}
