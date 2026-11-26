namespace GraKlikanie
{
    public partial class MainPage : ContentPage
    {
        public class Player : Entity
        {
            int _gold { get; set; }
            List<Weapon> weapons { get; set; }
        }

        public abstract class Enemy : Entity
        {
            protected int _dodgeChance { get; set; }
            protected Weapon weapon { get; set; }
        }

        public class MonsterEnemy : Enemy
        {
            int _attackSpeed { get; set; }
        }

        public class FlyingEnemy : Enemy
        {
            int _pierce { get; set; }
        }

        public class ArcaneEnemy : Enemy
        {
            int _magic { get; set; }
        }

        public abstract class Weapon
        {
            public string Name { get; private set; }
            public int Attack { get; private set; }

            public virtual void ShowData()
            {
                Console.WriteLine("====================================");
                Console.WriteLine($"{Name} ma {Attack} ATK");
            }
        }

        public class MeleeWeapon : Weapon
        {
            public int MultiplierAgainstMonster { get; set; }
        }

        public class RangedWeapon : Weapon
        {
            public int MultiplierAgainstFlying { get; set; }
        }

        public class MagicWeapon : Weapon
        {
            public int MultiplierAgainstArcane { get; set; }
        }

        public class Log
        {
            enum LogType { Attack, Transaction }

            private LogType _type { get; set; }
            public string Message { get; set; }
        }

        public MainPage()
        {
            InitializeComponent();
        }
    }
}
