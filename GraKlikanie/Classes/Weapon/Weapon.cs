using System.Diagnostics;

namespace GraKlikanie
{
    public abstract class Weapon
    {
        private const int BaseCost = 50;

        public string Name { get; private set; }
        public int Attack { get; private set; }
        public float Pierce { get; protected set; }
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
            UpgradeCost = BaseCost;
        }

        /// <summary>
        /// Metoda debugująca: wypisuje dane broni w oknie Output.
        /// </summary>
        public virtual void ShowData()
        {
            Debug.WriteLine("====================================");
            Debug.WriteLine($"{Name} (LV {Level}) ma {Attack} ATK, przebicie {Pierce} i mnożnik {Multiplier} przeciwko odpowiedniemu typowi Enemy");
        }

        public abstract int GetDamageAgainstEnemy(Enemy target);

        public virtual void LevelUp()
        {
            Level++;
            Attack++;
            UpgradeCost = (int)(BaseCost * Math.Pow(1.15, Level - 1));
        }
    }
}
