namespace GraKlikanie
{
    public abstract class Weapon
    {
        private const int _baseCost = 50;

        public string Name { get; private set; }
        public int Attack { get; private set; }
        public float Multiplier { get; private set; }
        public string WeaponSprite { get; private set; }

        public int Level { get; private set; }
        public int UpgradeCost { get; private set; }

        public Weapon(string name, int attack, float multiplier, string weaponSprite)
        {
            Name = name;
            Attack = attack;
            Multiplier = multiplier;
            WeaponSprite = weaponSprite;

            Level = 1;
            UpgradeCost = _baseCost;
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

        public int Upgrade(int goldAmount)
        {
            if (goldAmount < UpgradeCost) return 0;

            Level++;
            UpgradeCost = (int)(_baseCost * Math.Pow(1.15, Level));
            return goldAmount;
        }
    }
}
