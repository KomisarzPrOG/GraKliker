namespace GraKlikanie
{
    public partial class MainPage : ContentPage
    {
        public abstract class Entity
        {
            public string Name { get; private set; }
            public int HealthPoints { get; private set; }
            public int Strength { get; private set; }
            public int Defence { get; private set; }

            public virtual void ShowData()
            {
                Console.WriteLine("====================================");
                Console.WriteLine($"{Name} ma {HealthPoints} i jego statystki to:");
                Console.WriteLine($"Siła: {Strength}");
                Console.WriteLine($"Obrona: {Defence}");
            }

            public virtual void Attack(Entity target)
            {
                int damage = Strength;
                target.ReciveDamage(damage);
            }

            public virtual void ReciveDamage(int damage)
            {
                if (damage < 0) throw new Exception("Zadano ujemne obrażenia!");

                HealthPoints -= damage;
            }
        }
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

        public class MagicEnemy : Enemy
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

        public class MeleeWeapon
        {
            public MultiplierAgainstMonster
        }

        public MainPage()
        {
            InitializeComponent();
        }
    }
}
