namespace GraKlikanie
{
    public class Player : Entity
    {
        public int Gold { get; set; }
        public Weapon EquipedWeapon { get; set; }
        public List<Weapon> Weapons { get; set; }
        public string CurrentSprite { get; set; }
        private const int StatBaseCost = 40;
        private const int HealthPerLevel = 5;

        public int StrengthLevel { get; private set; } = 1;
        public int DefenceLevel { get; private set; } = 1;
        public int HealthLevel { get; private set; } = 1;

        public int StrengthCost => GetStatCost(StrengthLevel);
        public int DefenceCost => GetStatCost(DefenceLevel);
        public int HealthCost => GetStatCost(HealthLevel);

        /// <summary>
        /// Konstruktor
        /// </summary>
        public Player(string name = "Gracz", int healthPoints = 15, int strength = 1, int defence = 1) : base(name, healthPoints, strength, defence)
        {
            Gold = 0;
            Weapons = new List<Weapon>();

            MeleeWeapon sword = new MeleeWeapon("Miecz", 1, 1.4f, "playerspritesword.png");
            RangedWeapon bow = new RangedWeapon("Łuk", 1, 1.4f, "playerspritebow.png");
            MagicWeapon staff = new MagicWeapon("Kostur", 1, 1.4f, "playerspritestaff.png");

            Weapons.Add(sword);
            Weapons.Add(bow);
            Weapons.Add(staff);

            EquipedWeapon = Weapons[0]; // sword
            CurrentSprite = Weapons[0].WeaponSprite;
        }

        public override int Attack(Entity target)
        {
            if (target is not Enemy enemy)
                return base.Attack(target);

            int damage = Randomize(Strength + EquipedWeapon.GetDamageAgainstEnemy(enemy));
            return enemy.ReceiveDamage(damage, EquipedWeapon.Pierce);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="damage"></param>
        /// <param name="armorIgnore"></param>
        public override int ReceiveDamage(int damage, float armorIgnore = 0)
        {
            return base.ReceiveDamage(damage, armorIgnore);
        }

        public void EquipWeapon(Weapon weapon)
        {
            EquipedWeapon = weapon;
            CurrentSprite = weapon.WeaponSprite;
        }

        public void RecoverHealth(bool full = false)
        {
            if (CurrentHealthPoints >= HealthPoints) return;

            if (full) CurrentHealthPoints = HealthPoints;
            else CurrentHealthPoints += (int)(HealthPoints * 0.1);

            if (CurrentHealthPoints >= HealthPoints) CurrentHealthPoints = HealthPoints;
        } 

        public bool UpgradeWeapon(Weapon weapon)
        {
            if (Gold < weapon.UpgradeCost) return false;

            Gold -= weapon.UpgradeCost;
            weapon.LevelUp();
            return true;
        }

        private static int GetStatCost(int level) => (int)(StatBaseCost * Math.Pow(1.15, level - 1));

        private bool TryPay(int cost)
        {
            if (Gold < cost) return false;
            Gold -= cost;
            return true;
        }

        public bool UpgradeStrength()
        {
            if (!TryPay(StrengthCost)) return false;
            StrengthLevel++;
            Strength++;
            return true;
        }

        public bool UpgradeDefence()
        {
            if (!TryPay(DefenceCost)) return false;
            DefenceLevel++;
            Defence++;
            return true;
        }

        public bool UpgradeHealth()
        {
            if (!TryPay(HealthCost)) return false;
            HealthLevel++;
            HealthPoints += HealthPerLevel;
            CurrentHealthPoints += HealthPerLevel;
            return true;
        }
    }
}
