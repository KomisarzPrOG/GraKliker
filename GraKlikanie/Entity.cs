namespace GraKlikanie
{
    public partial class MainPage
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
    }
}
