namespace GraKlikanie
{
    public class Player : Entity
    {
        int _gold { get; set; }
        Weapon equipedWeapon { get; set; }
        List<Weapon> weapons { get; set; }
            
        /// <summary>
        /// Konstruktor
        /// </summary>
        public Player(string name = "Gracz", int healthPoints = 100, int strength = 1, int defence = 1) : base(name, healthPoints, strength, defence)
        {
            _gold = 0;
            weapons = new List<Weapon>();

            MeleeWeapon sword = new MeleeWeapon("Miecz", 10, 1.4f);
            RangedWeapon bow = new RangedWeapon("Łuk", 10, 1.4f);
            MagicWeapon staff = new MagicWeapon("Kostur", 10, 1.4f);

            weapons.Add(sword);
            weapons.Add(bow);
            weapons.Add(staff);

            equipedWeapon = weapons[0]; // sword
        }

        public override void Attack(Entity target)
        {
            int damage = Strength + equipedWeapon.Attack;



            target.ReciveDamage(damage);
        }

        /// <summary>
        /// Metoda wywoływana przy zejściu życia do 0. Po jej wywołaniu pojawia się ekran końcowy gry.
        /// </summary>
        protected override void Die()
        {
            base.Die();
        }
    }
}
