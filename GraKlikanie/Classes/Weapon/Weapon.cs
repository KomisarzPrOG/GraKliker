namespace GraKlikanie
{
    public abstract class Weapon
    {
        public string Name { get; private set; }
        public int Attack { get; private set; }
        public float Multiplier { get; private set; }
        public string WeaponSprite { get; private set; }

        public Weapon(string name, int attack, float multiplier, string weaponSprite)
        {
            Name = name;
            Attack = attack;
            Multiplier = multiplier;
            WeaponSprite = weaponSprite;
        }

        /// <summary>
        /// Show debug data about weapon
        /// </summary>
        public virtual void ShowData()
        {
            Console.WriteLine("====================================");
            Console.WriteLine($"{Name} ma {Attack} ATK i ma mnożnik {Multiplier} przeciwko odpowiedniemu typu Enemy");
        }

        public abstract int GetDamageAgainstEnemy(Enemy target);
    }
}
